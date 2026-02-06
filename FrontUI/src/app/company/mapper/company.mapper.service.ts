import {Injectable} from "@angular/core";
import { Company } from '../model/company';


@Injectable()
export class CompanyMapper {

  Map(response: any): Company {

    let result: Company = {
      id:response.id,
      companyName:response.companyName,
      logo:response.logo,
      email: response.email,
      telephone: response.telephone,
      siret: response.siret,
      tva: response.tva,
      title: response.title,
      address: response.address,
      postalCode: response.postalCode,
      town: response.town,
      country: response.country,
    };

    return result;
  }

  listMapper(response: any): Company[] {
    if(response==null) return [];
    
    let result: Company[] = [];
    response.items.forEach((serviceResponsItem: any) => {
      result.push(this.Map(serviceResponsItem));
    });
    
    return result;
  }
}
