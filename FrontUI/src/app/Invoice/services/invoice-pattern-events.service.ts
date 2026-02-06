import { EventEmitter, Injectable } from '@angular/core';
import { InvoicePattern } from '../model/invoice-pattern';

@Injectable({
  providedIn: 'root'
})
export class InvoicePatternEventsService {

  InvoicePatternCreated: EventEmitter<InvoicePattern> = new EventEmitter<InvoicePattern>();

  constructor() {
  }
}
