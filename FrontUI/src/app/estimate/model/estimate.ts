import { Currency } from 'src/app/user-settings/model/currency';
import { Client } from '../../client/model/client';
import { ISearchable } from '../../common/ISearchable';
import { InvoiceLine } from 'src/app/Invoice/model/InvoiceLine';

export class Estimate implements ISearchable {

  constructor(id: number) {
    this.id = id;
  }

  id: number;
  publishDate: Date | null=null;
  message: string = "";
  client!: Client;
  invoiceLines!: InvoiceLine[];
  currency!: Currency;
  userCompanyId: number = -1;
}
