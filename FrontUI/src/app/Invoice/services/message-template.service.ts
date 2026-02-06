import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from 'src/environments/environment';
import { MessasgeTemplateMapper } from '../mappers/message-template-mapper.service';
import { MessageTemplate } from '../model/message-template';
import { map } from 'rxjs';
import { TokenMapper } from '../mappers/token-mapper.service';

@Injectable({
  providedIn: 'root'
})
export class MessageTemplateService {
  
    constructor(private http: HttpClient, private mapper: MessasgeTemplateMapper,private tokenMapper: TokenMapper) { }
  
    getTokens() {
        return this.http.get(`${environment.apiURL}/messageTemplate/GetTokens`).pipe(map(response => this.tokenMapper.MapList(response)));
    }

    getlist(invoiceId:number) {
      return this.http.get(`${environment.apiURL}/messageTemplate?InvoiceId=${invoiceId}&PageNumber=1&PageSize=10`).pipe(map(response => this.mapper.Map(response)));
    }
    
    Add(pattern:MessageTemplate){
      return this.http.post(`${environment.apiURL}/messageTemplate`,pattern).pipe(map(response => this.mapper.MapMessasgeTemplate(response)));
    }
}
