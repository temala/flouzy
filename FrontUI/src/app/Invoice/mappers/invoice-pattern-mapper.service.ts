import { Injectable } from "@angular/core";
import { InvoicePattern } from "../model/invoice-pattern";

@Injectable()
export class InvoicePatternMapper {

  MapInvoicePattern(response: any): InvoicePattern {

    let result: InvoicePattern = {
      id:response.id,
      label:response.label,
      pattern: response.pattern,
      generatedPattern: response.generatedPattern
    };

    return result;
  }

  Map(serviceRespons: any): InvoicePattern[] {

    let result: InvoicePattern[] = [];
    serviceRespons.forEach((serviceResponsItem: any) => {
      result.push(this.MapInvoicePattern(serviceResponsItem));
    });

    return result;
  }
}
