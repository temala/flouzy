import { EventEmitter, Injectable } from '@angular/core';
import { Estimate } from '../model/estimate';
import { EstimateListItem } from '../model/estimate-list-item';
import { InvoiceLine } from 'src/app/Invoice/model/InvoiceLine';

@Injectable({
  providedIn: 'root'
})
export class EstimateEventsService {

  EstimateDeleted: EventEmitter<EstimateListItem> = new EventEmitter<EstimateListItem>();
  EstimateCreated: EventEmitter<EstimateListItem> = new EventEmitter<EstimateListItem>();
  EstimateUpdated: EventEmitter<Estimate> = new EventEmitter<Estimate>();
  EstimateLineDeleted: EventEmitter<InvoiceLine> = new EventEmitter<InvoiceLine>();
  InvoiceLineUpdated: EventEmitter<EstimateListItem> = new EventEmitter<EstimateListItem>();

  constructor() {
  }
}
