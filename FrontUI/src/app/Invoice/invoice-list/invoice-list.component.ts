import { AfterViewInit, Component, ViewChild } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';

import { InvoiceAddComponent } from '../invoice-add/invoice-add.component';
import { Invoice } from '../model/invoice';
import { InvoiceListItem } from '../model/invoice-list-item';
import { InvoiceEventsService } from '../services/invoice-events.service';
import { InvoiceService } from '../services/invoice.service';
import { UserSettingsService } from 'src/app/user-settings/service/user-settings.service';

@Component({
  selector: 'app-invoice-list',
  templateUrl: './invoice-list.component.html',
  styleUrls: ['./invoice-list.component.scss']
})
export class InvoiceListComponent implements AfterViewInit {


  @ViewChild(MatSort) sort = new MatSort();

  public displayedColumns: string[] = ['identifier', 'client','date','dueDate','TTC','status', 'actions'];

  public invoices!: MatTableDataSource<InvoiceListItem>;

  public selectedInvoice!: InvoiceListItem;

  constructor(public addInvoiceDialog: MatDialog, private invoiceServices: InvoiceService,eventsServices: InvoiceEventsService, private userSettingsService:UserSettingsService) {
    eventsServices.InvoiceDeleted.subscribe(item=>this.removeDeletedItem(item));
    eventsServices.InvoiceCreated.subscribe(item=>this.addCreatedItem(item));
    eventsServices.InvoiceUpdated.subscribe(item=>this.updateItemStatus(item));
    eventsServices.InvoiceLineUpdated.subscribe(item=>this.updateItem(item));

  }

  updateItemStatus(item: Invoice): void {
    const index = this.invoices.data.findIndex(i => i.id === item.id);
    if (index !== -1) {
      this.invoices.data[index].status = item.status;
      this.invoices._updateChangeSubscription();
    }

  }

  updateItem(item: InvoiceListItem): void {
    const index = this.invoices.data.findIndex(i => i.id === item.id);
    if (index !== -1) {
      this.invoices.data[index] = item;
      this.invoices._updateChangeSubscription();
    }
  }

  openDialog(): void {
    this.addInvoiceDialog.open(InvoiceAddComponent, {
      width: '70vw',
      maxWidth: '100vw',
      maxHeight: '100vh',
      panelClass: 'custom-dialog-box'
    });
  }

  ngAfterViewInit(): void {
    this.invoiceServices.getlist(this.userSettingsService.getUserCompnayId()).subscribe(invoices => {
      this.invoices = new MatTableDataSource(invoices);
      this.invoices.sort = this.sort;
    });
  }

  find(keyword: string) {
    this.invoiceServices.find(keyword).subscribe(invoices => {
      this.invoices = new MatTableDataSource(invoices);
      this.invoices.sort = this.sort;
    });
  }

  onInvoiceSelected(invoice: InvoiceListItem) {
    this.selectedInvoice = invoice;
  }

  unselectInvoice() {
    this.selectedInvoice= null as any;
  }

  addCreatedItem(insertedInvoice:InvoiceListItem) {
    this.invoices.data.push(insertedInvoice);
    this.invoices.data = [...this.invoices.data];
    this.selectedInvoice = insertedInvoice;
  }

  removeDeletedItem(invoiceItem:InvoiceListItem) {
    this.unselectInvoice();
    this.invoices.data = this.invoices.data.filter(item => {
      return item !== invoiceItem;
    });
  }

}
