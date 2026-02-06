import { AfterViewInit, Component, ViewChild } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';

import { ClientListItem } from '../model/client-list-item';
import { ClientEventsService } from '../services/client-events.service';
import { ClientListOptions, ClientService } from '../services/client.service';
import { ClientAddComponent } from './../client-add/client-add.component';
import { UserSettingsService } from 'src/app/user-settings/service/user-settings.service';

@Component({
  selector: 'app-client-list',
  templateUrl: './client-list.component.html',
  styleUrls: ['./client-list.component.scss']
})
export class ClientListComponent implements AfterViewInit {

  @ViewChild(MatSort) sort = new MatSort();

  public displayedColumns: string[] = ['id', 'name', 'openInvoicesGrossTotal', 'paidInvoicesGrossTotal', 'actions'];

  public clients!: MatTableDataSource<ClientListItem>;

  public selectedClient!: ClientListItem;

  constructor(public addClientDialog: MatDialog, private clientServices: ClientService, private userSettingsService: UserSettingsService, eventsServices: ClientEventsService) {
    eventsServices.ClientDeleted.subscribe(item => this.removeDeletedItem(item));
    eventsServices.ClientCreated.subscribe(item => this.addCreatedItem(item));
  }

  openDialog(): void {
    this.addClientDialog.open(ClientAddComponent, {
      width: '70vw',
      maxWidth: '100vw',
      maxHeight: '100vh',
      panelClass: 'custom-dialog-box'
    });
  }

  ngAfterViewInit(): void {
    var companyId = this.userSettingsService.getUserCompnayId();
    this.clientServices.getlist(companyId, new ClientListOptions()).subscribe(clients => {
      this.clients = new MatTableDataSource(clients);
      this.clients.sort = this.sort;
    });
  }

  find(keyword: string) {
    this.clientServices.find(keyword).subscribe(clients => {
      this.clients = new MatTableDataSource(clients);
      this.clients.sort = this.sort;
    });
  }

  onClientSelected(client: ClientListItem) {
    this.selectedClient = client;
  }

  addCreatedItem(insertedClient: ClientListItem) {
    this.clients.data.push(insertedClient);
    this.clients.data = [...this.clients.data];
    this.selectedClient = insertedClient;
  }

  removeDeletedItem(clientItem: ClientListItem) {
    this.unselectClient();
    this.clients.data = this.clients.data.filter(item => {
      return item !== clientItem;
    });
  }

  unselectClient() {
    this.selectedClient = null as any;
  }
}
