import { HttpClient, HttpResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom, map } from 'rxjs';
import { environment } from 'src/environments/environment';

import { EstimateMapper } from '../mappers/estimate-mapper.service';
import { Estimate } from '../model/estimate';

@Injectable({
  providedIn: 'root'
})
export class EstimateService {

  constructor(private http: HttpClient, private mapper: EstimateMapper) { }

  find(keyword: string) {
    return this.http.get(`${environment.fakeApiURL}/find-estimates?keyword=${keyword}`).pipe(map(response => this.mapper.Map(response)));
  }

  getlist(companyId:number) {
    return this.http.get(`${environment.apiURL}/estimates?PageNumber=1&PageSize=10&UserCompanyId=${companyId}`).pipe(map(response => this.mapper.Map(response)));
  }

  getEstimate(id: number) {
    return this.http.get(`${environment.apiURL}/estimates/GetEstimateDetails?id=${id}`).pipe(map(response => this.mapper.MapEstimate(response)));
  }

  Update(estimate:Estimate){
    return this.http.put(`${environment.apiURL}/estimates?id=${estimate.id}`,estimate).pipe(map(response => this.mapper.MapEstimate(response)));
  }

  Add(estimate:Estimate){
    return this.http.post(`${environment.apiURL}/estimates`,estimate).pipe(map(response => this.mapper.MapEstimateListItem(response)));
  }

  Delete(id:number){
    return this.http.delete(`${environment.apiURL}/estimates/${id}`);
  }

  GenerateEstimatesPdf(id: number): Promise<HttpResponse<Blob>> {
    return firstValueFrom(this.http.get(`${environment.apiURL}/estimates/GenerateEstimatePdf?id=${id}`, {
      responseType: 'blob',
      observe: 'response'
    }));
  }

  SendEstimateToClientEmail(estimate:Estimate){
    return this.http.post(`${environment.apiURL}/estimates/SendEstimateToClientEmail`,estimate).pipe(map(response => this.mapper.MapEstimateListItem(response)));
  }
}
