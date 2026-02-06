import { Injectable } from '@angular/core';

import { Currency } from '../model/currency';


@Injectable()
export class CurrenciesMapper {

  Map(response: any): Currency {

    let result: Currency = {
      id: response.id,
      code: response.code,
      name: response.name,
      symbol: response.symbol
    };

    return result;
  }

  MapList(response: any): Currency[] {

    let result: Currency[] = [];

    response.currencies.forEach((serviceResponsItem: any) => {
      result.push(this.Map(serviceResponsItem));
    });

    return result;
  }

}
