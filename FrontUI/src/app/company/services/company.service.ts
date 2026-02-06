import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import { environment } from 'src/environments/environment';
import { CompanyMapper } from '../mapper/company.mapper.service';
import { Company } from '../model/company';

@Injectable({
  providedIn: 'root'
})

export class CompanyService {

  constructor(private http: HttpClient, private mapper: CompanyMapper) { }

  getCompany(companyId) {
    return this.http.get(`${environment.apiURL}/userCompany?id=${companyId}`).pipe(map(response => this.mapper.Map(response)));
  }

  Update(company:Company){
    return this.http.put(`${environment.apiURL}/userCompany?id=${company["id"]}`,company).pipe(map(response => this.mapper.Map(response)));
  }

  Add(company:Company){
    return this.http.post(`${environment.apiURL}/userCompany`,company).pipe(map(response => this.mapper.Map(response)));
  }

  UploadPhoto(photo: File,userCompanyId: string): Observable<any> {
    const formData: FormData = new FormData();
    formData.append('photo', photo, photo.name);
    formData.append('userCompanyId',userCompanyId)

    return this.http.post(`${environment.apiURL}/userCompany/UploadLogo`, formData);
  }
}
