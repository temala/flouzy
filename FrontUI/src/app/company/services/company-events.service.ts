import { EventEmitter, Injectable } from '@angular/core';
import { Company } from '../model/company';

@Injectable({
  providedIn: 'root'
})
export class CompanyEventsService {

  CompanyCreated: EventEmitter<Company> = new EventEmitter<Company>();
  CompanyUpdated: EventEmitter<Company> = new EventEmitter<Company>();
  CompanyLogoUpdated: EventEmitter<string> = new EventEmitter<string>();

  constructor() {
  }
}
