import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot } from '@angular/router';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { InvoiceService } from './invoice.service';
import { Invoice } from '../model/invoice';
import { EstimateService } from 'src/app/estimate/services/estimate.service';

@Injectable({
  providedIn: 'root',
})
export class InvoiceQueryParamResolver  {
  constructor(private invoiceService: InvoiceService,private estimateService: EstimateService) {}

  resolve(route: ActivatedRouteSnapshot): Observable<any>| Invoice {
    const id = route.queryParams['id'];
    if (id) {
      const isEstimate = route.queryParams['isEstimate'];
      if(isEstimate){
        return this.estimateService.getEstimate(id).pipe(
          catchError((error) => {
            console.error('Error fetching invoice data', error);
            return of(null);
          }));
      }else{
      return this.invoiceService.getInvoice(id).pipe(
        catchError((error) => {
          console.error('Error fetching invoice data', error);
          return of(null);
        })
      );}
    }
    return of(null);
  }
}
