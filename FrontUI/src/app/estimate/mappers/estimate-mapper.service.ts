import { Injectable } from '@angular/core';
import * as moment from 'moment';
import { Estimate } from '../model/estimate';
import { EstimateListItem } from '../model/estimate-list-item';
import { InvoiceLine } from 'src/app/Invoice/model/InvoiceLine';


@Injectable()
export class EstimateMapper {

  MapEstimate(response: any): Estimate {

    const publishDate = (response.publishDate!=null)? moment(response.publishDate).toDate():null
    let result: Estimate = {
      id:response.id,
      publishDate: publishDate,
      message: response.message,
      client:response.client,
      currency:response.currency,
      userCompanyId:response.userCompanyId,
      invoiceLines: response.invoiceLines.map(l => {
        let line = new InvoiceLine();
        line.id=l.id;
        line.product = l.product;
        line.date = new Date(l.date);
        line.quantity = l.quantity;
        line.unit = l.unit;
        return line;
      }),
    };

    return result;
  }

  MapEstimateListItem(serviceResponsItem: any): EstimateListItem {
    return new EstimateListItem(serviceResponsItem.id,serviceResponsItem.client,serviceResponsItem.totalTTC, serviceResponsItem.currency, moment(serviceResponsItem.publishDate).toDate());
  }

  MapInvoiceNextId(response: any): number {
    return response.nextInvoiceId;
  }

  Map(serviceRespons: any): EstimateListItem[] {

    let result: EstimateListItem[] = [];
    serviceRespons.items.forEach((serviceResponsItem: any) => {
      const publishDate = (serviceResponsItem.publishDate!=null)? moment(serviceResponsItem.publishDate).toDate():null
      result.push(new EstimateListItem(serviceResponsItem.id,serviceResponsItem.client,serviceResponsItem.totalTTC, serviceResponsItem.currency, publishDate))
    });

    return result;
  }
}
