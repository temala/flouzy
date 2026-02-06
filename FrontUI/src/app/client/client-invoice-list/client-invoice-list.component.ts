import { Component, Input, OnChanges, SimpleChanges, ViewChild } from '@angular/core';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';

import { ClientInvoiceListItem } from '../model/ClientInvoiceListItem';
import { ClientService } from '../services/client.service';
import { ClientListItem } from './../model/client-list-item';

@Component({
  selector: 'app-client-invoice-list',
  templateUrl: './client-invoice-list.component.html',
  styleUrls: ['./client-invoice-list.component.scss']
})
export class ClientInvoiceListComponent implements  OnChanges {

  @Input() client!: ClientListItem;

  @ViewChild(MatSort) sort = new MatSort();

  public displayedColumns: string[] = ['invoiceNumber', 'totalTTC', 'totalHT', 'tax', 'issueDate', 'dueDate', 'daysToPay', 'actions'];

  public invoices!: MatTableDataSource<ClientInvoiceListItem>;

  constructor(private clientServices: ClientService) { }


  ngOnChanges(changes: SimpleChanges): void {
    if(changes['client']){
      this.loadInvoices();
    }

  }

  private loadInvoices(): void {
    this.clientServices.getInvoiceList(this.client.id).subscribe(invoices => {
      this.invoices = new MatTableDataSource(invoices);
      this.invoices.sort = this.sort;
    });
  }

}
