import { Injectable } from '@angular/core';
import { ActivatedRouteSnapshot } from '@angular/router';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { EstimateService } from './estimate.service';

@Injectable({
  providedIn: 'root',
})
export class EstimateQueryParamResolver  {
  constructor(private invoiceService: EstimateService) {}

  resolve(route: ActivatedRouteSnapshot): Observable<any> {
    const id = route.queryParams['id'];
    if (id) {
      return this.invoiceService.getEstimate(id).pipe(
        catchError((error) => {
          console.error('Error fetching estimate data', error);
          return of(null);
        })
      );
    }
    return of(null);
  }
}
