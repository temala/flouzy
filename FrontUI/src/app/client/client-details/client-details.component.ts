import { Component, Input, OnChanges, OnInit, SimpleChanges } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';

import { ClientDeleteMessageComponent } from '../client-delete-message/client-delete-message.component';
import { ClientUpdateComponent } from '../client-update/client-update.component';
import { Client } from '../model/client';
import { ClientListItem } from '../model/client-list-item';
import { ClientEventsService } from '../services/client-events.service';
import { ClientService } from '../services/client.service';

@Component({
  selector: 'app-client-details',
  templateUrl: './client-details.component.html',
  styleUrls: ['./client-details.component.scss']
})
export class ClientDetailsComponent implements OnInit, OnChanges {

  @Input() selectedClient!: ClientListItem;

  public clientInfo!: Client;

  constructor(public updateClientDialog: MatDialog, public deleteClientDialog: MatDialog, private clientServices: ClientService,eventsServices: ClientEventsService) {
    eventsServices.ClientUpdated.subscribe(item => this.updateItem(item));
  }

  ngOnChanges(_: SimpleChanges): void {
    this.getClientInfo();
  }

  ngOnInit(): void {
    this.getClientInfo();
  }

  getClientInfo() {
    if (this.selectedClient)
      this.clientServices.getClient(this.selectedClient.id).subscribe(clientResult => {
        this.clientInfo = clientResult;
      });
  }

  onEdit() {
    this.updateClientDialog.open(ClientUpdateComponent, {
      width: '70vw',
      maxWidth: '100vw',
      maxHeight: '100vh',
      panelClass: 'custom-dialog-box',
      data: this.clientInfo
    });
  }

  onDelete() {
    this.deleteClientDialog.open(ClientDeleteMessageComponent, {
      width: '50vw',
      maxWidth: '100vw',
      maxHeight: '100vh',
      panelClass: 'custom-dialog-box',
      data: this.selectedClient
    });
  }

  updateItem(client:Client) {
    this.clientInfo = client;
    this.selectedClient.name = client.name;
  }
}
