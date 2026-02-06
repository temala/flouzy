import { HttpClient, HttpResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom, map } from 'rxjs';
import { environment } from 'src/environments/environment';

import { InvoiceMapper } from '../mappers/invoice-mapper.service';
import { EmailInfo } from '../model/email-info';
import { Invoice } from '../model/invoice';

@Injectable({
  providedIn: 'root'
})
export class InvoiceService {

  constructor(private http: HttpClient, private mapper: InvoiceMapper) { }

  find(keyword: string) {
    return this.http.get(`${environment.fakeApiURL}/find-invoices?keyword=${keyword}`).pipe(map(response => this.mapper.Map(response)));
  }

  getlist(companyId:number) {
    return this.http.get(`${environment.apiURL}/invoices?PageNumber=1&PageSize=10&UserCompanyId=${companyId}`).pipe(map(response => this.mapper.Map(response)));
  }

  getInvoice(id: number) {
    return this.http.get(`${environment.apiURL}/invoices/GetInvoiceDetails?id=${id}`).pipe(map(response => this.mapper.MapInvoice(response)));
  }

  Update(invoice:Invoice){
    return this.http.put(`${environment.apiURL}/invoices?id=${invoice.id}`,invoice).pipe(map(response => this.mapper.MapInvoice(response)));
  }

  UpdateStatus(invoice:Invoice){
    return this.http.put(`${environment.apiURL}/invoices/UpdateStatus?id=${invoice.id}`,invoice).pipe(map(response => this.mapper.MapInvoice(response)));
  }

  Add(invoice:Invoice){
    return this.http.post(`${environment.apiURL}/invoices`,invoice).pipe(map(response => this.mapper.MapInvoiceListItem(response)));
  }

  Delete(id:number){
    return this.http.delete(`${environment.apiURL}/invoices/${id}`);
  }

  GenerateInvoicePdf(id: number): Promise<HttpResponse<Blob>> {
    return firstValueFrom(this.http.get(`${environment.apiURL}/invoices/GenerateInvoicePdf?id=${id}`, {
      responseType: 'blob',
      observe: 'response'
    }));
  }

  PreviewInvoice(id: number): Promise<HttpResponse<Blob>> {
    return firstValueFrom(this.http.get(`${environment.apiURL}/invoices/PreviewInvoice?id=${id}`, {
      responseType: 'blob',
      observe: 'response'
    }));
  }

  SendInvoiceToClientEmail(emailInfo:EmailInfo){
    return this.http.post(`${environment.apiURL}/invoices/SendInvoiceToClientEmail`,emailInfo).pipe(map(response => this.mapper.MapInvoiceListItem(response)));
  }

  SendInvoiceReminder(emailInfo:EmailInfo){
    return this.http.post(`${environment.apiURL}/invoices/SendInvoiceReminder`,emailInfo).pipe(map(response => this.mapper.MapInvoiceListItem(response)));
  }
}
