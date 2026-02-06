import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { environment } from 'src/environments/environment';

import { CurrenciesMapper } from '../mapper/currency-mapper.service';
import { Currency } from '../model/currency';

@Injectable({
  providedIn: 'root'
})
export class CurrenciesService {

  constructor(private http: HttpClient,private mapper: CurrenciesMapper) {}

  fetchCurrencies(): Observable<Currency[]> {
    return this.http.get(`${environment.apiURL}/currencies`).pipe(map(response => this.mapper.MapList(response)));
  }
}
