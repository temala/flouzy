import { Injectable } from '@angular/core';
import { HttpClient, HttpContext } from '@angular/common/http';
import { environment } from 'src/environments/environment';
import { ISearchService } from '../../common/IService';
import { ClientListItem } from "../model/client-list-item";
import { map } from 'rxjs';
import { ClientMapper } from '../mappers/client-mapper.service';
import { Client } from '../model/client';
import { SkipLoading } from 'src/app/loading/service/loading-interceptor';

@Injectable({
  providedIn: 'root'
})
export class ClientService implements ISearchService<ClientListItem> {

  constructor(private http: HttpClient, private mapper: ClientMapper) { }

  find(keyword: string) {
    return this.http.get(`${environment.fakeApiURL}/find-clients?keyword=${keyword}`).pipe(map(response => this.mapper.Map(response)));
  }

  getlist(companyId: number,options?:ClientListOptions) {
    return this.http.get(`${environment.apiURL}/clients?PageNumber=1&PageSize=10&UserCompanyId=${companyId}`,{
      context: new HttpContext().set(SkipLoading, options?.skipLoading),
    }).pipe(map(response => this.mapper.Map(response)));
  }

  getClient(id: number) {
    return this.http.get(`${environment.apiURL}/clients/GetClientDetails?id=${id}`).pipe(map(response => this.mapper.MapClient(response)));
  }

  getInvoiceList(id: number) {
    return this.http.get(`${environment.apiURL}/clients/GetClientInvoices?id=${id}`).pipe(map(response => this.mapper.MapClientInvoices(response)));
  }

  Update(client:Client){
    return this.http.put(`${environment.apiURL}/clients?id=${client.id}`,client).pipe(map(response => this.mapper.MapClient(response)));
  }

  Add(client:Client){
    return this.http.post(`${environment.apiURL}/clients`,client).pipe(map(response => this.mapper.MapClientListItem(response)));
  }

  Delete(id:number){
    return this.http.delete(`${environment.apiURL}/clients/${id}`);
  }
}

export class ClientListOptions {
  constructor(public skipLoading: boolean = false) {}
}
