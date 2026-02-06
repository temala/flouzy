import { Component, Input, OnChanges, OnInit, SimpleChanges } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { NavigationExtras, Router } from '@angular/router';

import { EstimateDeleteMessageComponent } from '../estimate-delete-message/estimate-delete-message.component';
import { Estimate } from '../model/estimate';
import { EstimateListItem } from '../model/estimate-list-item';
import { EstimateEventsService } from '../services/estimate-events.service';
import { EstimateService } from '../services/estimate.service';

@Component({
  selector: 'app-estimate-details',
  templateUrl: './estimate-details.component.html',
  styleUrls: ['./estimate-details.component.scss']
})
export class EstimateDetailsComponent implements OnInit, OnChanges {
  pdfSrc: SafeResourceUrl | null = null;

  @Input() selectedEstimate!: EstimateListItem;

  displayedColumns: string[] = ['description', 'date', 'qte', 'unit', 'priceHT', 'tva', 'priceTTC'];

  isSending: boolean = false;

  public get totalHT(): number {
    return this.estimateInfo.invoiceLines.map(l => l.product.priceHT * l.quantity).reduce((x, y) => x + y, 0);
  }

  public get tva(): number {
    return this.estimateInfo.invoiceLines.map(l => (l.product.priceHT * l.quantity * l.product.tva) / 100).reduce((x, y) => x + y, 0);
  }

  public get total(): number {
    return this.totalHT + this.tva;
  }

  public estimateInfo!: Estimate;

  constructor(private router: Router, public deleteEstimateDialog: MatDialog, private estimateServices: EstimateService, private eventsServices: EstimateEventsService, private sanitizer: DomSanitizer) {

  }

  ngOnChanges(_: SimpleChanges): void {
    this.getEstimateInfo();
    this.onClosePdf();
  }

  ngOnInit(): void {
    this.getEstimateInfo();
  }

  getEstimateInfo() {
    if (this.selectedEstimate)
      this.estimateServices.getEstimate(this.selectedEstimate.id).subscribe(estimateResult => {
        this.estimateInfo = estimateResult;
      });
  }

  onEdit() {
    const navigationExtras: NavigationExtras = {
      queryParams: { id: this.estimateInfo.id },
    };

    this.router.navigate(['estimate/update-estimate'], navigationExtras);
  }

  onDelete() {
    this.deleteEstimateDialog.open(EstimateDeleteMessageComponent, {
      width: '50vw',
      maxWidth: '100vw',
      maxHeight: '100vh',
      panelClass: 'custom-dialog-box',
      data: this.selectedEstimate
    });
  }

  onCopy() {
    const navigationExtras: NavigationExtras = {
      queryParams: { id: this.estimateInfo.id },
    };

    this.router.navigate(['estimate/create-estimate'], navigationExtras);
  }

  onExportPdf() {
    this.estimateServices.GenerateEstimatesPdf(this.estimateInfo.id).then(response => {
      const contentDisposition = response.headers.get('Content-Disposition');
      let fileName = 'estimate.pdf';
      if (contentDisposition) {
        const matches = /filename\*?=(?:UTF-8''|\"?)([^;\n]*)\"?/.exec(contentDisposition);
        if (matches && matches[1]) {
          fileName = decodeURIComponent(matches[1].replace(/['"]/g, '').trim());
        }
      }
      const blob = new Blob([response.body as BlobPart], { type: 'application/pdf' });
      const downloadURL = window.URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = downloadURL;
      link.download = fileName;
      link.click();
      window.URL.revokeObjectURL(downloadURL);
    });

  }

  onClosePdf() {
    this.pdfSrc = null;
  }

  SendEstimateToClientEmail() {
    this.isSending = true;
    this.estimateServices.SendEstimateToClientEmail(this.estimateInfo).subscribe(response => {
      this.isSending = false;
      this.eventsServices.InvoiceLineUpdated.emit(response);
    }, _ => this.isSending = false);
  }

  tranformIntoInvoice() {

    const navigationExtras: NavigationExtras = {
      queryParams: { id: this.estimateInfo.id, isEstimate: true },
    };

    this.router.navigate(['invoice/create-invoice'], navigationExtras);
  }
}
