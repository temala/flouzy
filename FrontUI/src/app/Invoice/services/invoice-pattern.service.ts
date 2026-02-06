import { HttpClient, HttpContext } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { map } from 'rxjs';
import { SkipLoading } from 'src/app/loading/service/loading-interceptor';
import { environment } from 'src/environments/environment';

import { InvoicePatternMapper } from '../mappers/invoice-pattern-mapper.service';
import { InvoicePattern } from '../model/invoice-pattern';
import { TokenMapper } from '../mappers/token-mapper.service';

@Injectable({
    providedIn: 'root'
  })
  export class InvoicePatternService {
  
    constructor(private http: HttpClient, private mapper: InvoicePatternMapper,private tokenMapper: TokenMapper) { }
  
    getTokens() {
        return this.http.get(`${environment.apiURL}/invoiceIdPatterns/GetTokens`).pipe(map(response => this.tokenMapper.MapList(response)));
    }

    getlist(options: InvoicePatternListOptions) {
      var clientIdOption = "";
      if(options.clientId){
        clientIdOption = `clientId=${options.clientId}`;
      }
      return this.http.get(`${environment.apiURL}/invoiceIdPatterns?${clientIdOption}`,{
        context: new HttpContext().set(SkipLoading, options.skipLoading),
      }).pipe(map(response => this.mapper.Map(response)));
    }
    
    Add(pattern:InvoicePattern){
      return this.http.post(`${environment.apiURL}/invoiceIdPatterns`,pattern).pipe(map(response => this.mapper.MapInvoicePattern(response)));
    }
  }
  export class InvoicePatternListOptions {
    constructor(public clientId?:number, public skipLoading: boolean = false) {}
  }
  