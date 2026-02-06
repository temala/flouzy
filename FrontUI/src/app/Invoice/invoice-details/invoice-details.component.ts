import {Component, Input, OnChanges, OnInit, SimpleChanges} from '@angular/core';
import {MatDialog} from '@angular/material/dialog';
import {MatSnackBar} from '@angular/material/snack-bar';
import {DomSanitizer, SafeResourceUrl} from '@angular/platform-browser';
import {NavigationExtras, Router} from '@angular/router';
import {UserSettingsService} from 'src/app/user-settings/service/user-settings.service';

import {InvoiceDeleteMessageComponent} from '../invoice-delete-message/invoice-delete-message.component';
import {InvoiceEmailInfoComponent} from '../invoice-email-info/invoice-email-info.component';
import {Invoice} from '../model/invoice';
import {InvoiceListItem} from '../model/invoice-list-item';
import {InvoiceStatus} from '../model/InvoiceStatus';
import {InvoiceEventsService} from '../services/invoice-events.service';
import {InvoiceService} from '../services/invoice.service';
import {CurrencyMismatchDialogComponent} from '../currency-mismatch-dialog/currency-mismatch-dialog.component';

@Component({
  selector: 'app-invoice-details',
  templateUrl: './invoice-details.component.html',
  styleUrls: ['./invoice-details.component.scss']
})
export class InvoiceDetailsComponent implements OnInit, OnChanges {
  pdfSrc: SafeResourceUrl | null = null;

  @Input() selectedInvoice!: InvoiceListItem;

  displayedColumns: string[] = ['description', 'date', 'qte', 'unit', 'priceHT', 'tva', 'priceTTC'];

  isSending: boolean = false;

  public get totalHT(): number {
    return this.invoiceInfo.invoiceLines.map(l => l.product.priceHT * l.quantity).reduce((x, y) => x + y, 0);
  }

  public get tva(): number {
    return this.invoiceInfo.invoiceLines.map(l => (l.product.priceHT * l.quantity * l.product.tva) / 100).reduce((x, y) => x + y, 0);
  }

  public get total(): number {
    return this.totalHT + this.tva;
  }

  public invoiceInfo!: Invoice;

  constructor(
    private router: Router,
    public dialog: MatDialog,
    private invoiceServices: InvoiceService,
    private eventsServices: InvoiceEventsService,
    private sanitizer: DomSanitizer,
    private userSettingsService: UserSettingsService,
    private invoiceService: InvoiceService,
    private snackBar: MatSnackBar,
  ) {
  }

  ngOnChanges(_: SimpleChanges): void {
    this.getInvoiceInfo();
    this.onClosePdf();
  }

  ngOnInit(): void {

  }

  getInvoiceInfo() {
    if (this.selectedInvoice)
      this.invoiceServices.getInvoice(this.selectedInvoice.id).subscribe(invoiceResult => {
        this.invoiceInfo = invoiceResult;
      });
  }

  onEdit() {
    this.checkCurrency(() => {
      const navigationExtras: NavigationExtras = {
        queryParams: {id: this.invoiceInfo.id},
      };

      this.router.navigate(['invoice/update-invoice'], navigationExtras);
    });
  }

  onDelete() {
    this.dialog.open(InvoiceDeleteMessageComponent, {
      width: '50vw',
      maxWidth: '100vw',
      maxHeight: '100vh',
      panelClass: 'custom-dialog-box',
      data: this.selectedInvoice
    });
  }

  onCopy() {
    this.checkCurrency(() => {
      const navigationExtras: NavigationExtras = {
        queryParams: {id: this.invoiceInfo.id},
      };

      this.router.navigate(['invoice/create-invoice'], navigationExtras);
    });
  }

  onExportPdf() {
    this.invoiceServices.GenerateInvoicePdf(this.invoiceInfo.id).then(response => {
      const contentDisposition = response.headers.get('Content-Disposition');
      let fileName = 'invoice.pdf';
      if (contentDisposition) {
        const matches = /filename\*?=(?:UTF-8''|\"?)([^;\n]*)\"?/.exec(contentDisposition);
        if (matches && matches[1]) {
          fileName = decodeURIComponent(matches[1].replace(/['"]/g, '').trim());
        }
      }
      const blob = new Blob([response.body as BlobPart], {type: 'application/pdf'});
      const downloadURL = window.URL.createObjectURL(blob);
      const link = document.createElement('a');
      link.href = downloadURL;
      link.download = fileName;
      link.click();
      window.URL.revokeObjectURL(downloadURL);
      if (this.invoiceInfo.status == InvoiceStatus.Draft) {
        this.invoiceInfo.status = InvoiceStatus.Created;
        this.invoiceServices.UpdateStatus(this.invoiceInfo).subscribe(_ => {
          this.eventsServices.InvoiceUpdated.emit(this.invoiceInfo);
        });
      }
    });

  }

  onPreviewPdf() {
    this.invoiceServices.PreviewInvoice(this.invoiceInfo.id).then(response => {
      const blob = new Blob([response.body as BlobPart], {type: 'application/pdf'});
      const pdfUrl = window.URL.createObjectURL(blob);
      this.pdfSrc = this.sanitizer.bypassSecurityTrustResourceUrl(pdfUrl);
    });
  }

  onClosePdf() {
    this.pdfSrc = null;
  }

  SendInvoiceToClientEmail() {
    this.isSending = true;

    this.fillInvoiceEmailInfos(emailInfo => {
      if (emailInfo) {
        this.invoiceServices.SendInvoiceToClientEmail(emailInfo).subscribe(response => {
          this.isSending = false;
          if (response.status == InvoiceStatus.Sent) {
            this.invoiceInfo.status = InvoiceStatus.Sent;
            this.eventsServices.InvoiceLineUpdated.emit(response);
            this.onSentSuccess();
          }
        }, _ => {
          this.onSentFail();
          return this.isSending = false;
        });
      }
    });
  }

  SendReminder() {
    this.fillInvoiceEmailInfos(emailInfo => {
      if (emailInfo) {
        this.invoiceService.SendInvoiceReminder(emailInfo).subscribe(this.SendInvoiceHandler()
        );
      }
    });
  }

  fillInvoiceEmailInfos(next: (value: any) => void) {
    if (this.invoiceInfo.id) {
      const data = {invoiceId: this.invoiceInfo.id}
      if (this.invoiceInfo.client.email) {
        data['clientEmail'] = this.invoiceInfo.client.email;
      }
      const dialogRef = this.dialog.open(InvoiceEmailInfoComponent, {
        width: '70vw',
        height: '70vh',
        maxWidth: '100vw',
        maxHeight: '100vh',
        data: data
      });

      dialogRef.afterClosed().subscribe(result => {
        // If result is null or undefined, it means the dialog was cancelled
        if (result === null || result === undefined || result === "") {
          this.isSending = false;
        }

        if (next) {
          next(result);
        }
      });
    }
  }

  private SendInvoiceHandler() {
    return {
      next: (_) => {
        this.onSentSuccess();
      },
      error: (_) => {
        this.onSentFail();
      }
    };
  }

  onSentSuccess() {
    const successMessage = $localize`:@@invoiceSuccess:Invoice sent successfully!`;
    const closeLabel = $localize`:@@close:Close`;
    this.snackBar.open(successMessage, closeLabel, {
      duration: 3000,
      verticalPosition: 'top',
      horizontalPosition: 'right',
      panelClass: ['success-snackbar']
    });
  }

  onSentFail() {
    const errorMessage = $localize`:@@invoiceError:Failed to send invoice.`;
    const closeLabel = $localize`:@@close:Close`;
    this.snackBar.open(errorMessage, closeLabel, {
      duration: 3000,
      verticalPosition: 'top',
      horizontalPosition: 'right',
      panelClass: ['error-snackbar']
    });
  }

  checkCurrency(next: () => void): void {
    var currency = this.userSettingsService.getUserSetting()!.currency;
    if (currency.code !== this.invoiceInfo.currency.code) {
      const dialogRef = this.dialog.open(CurrencyMismatchDialogComponent, {
        width: '70vw',
        maxWidth: '100vw',
        maxHeight: '100vh',
        data: {
          invoiceCurrency: this.invoiceInfo.currency
        }
      });

      dialogRef.afterClosed().subscribe(result => {
        if (result === 'changeCurrency' || result === 'continue') {
          next();
        }
      });
    } else {
      next();
    }
  }
}
