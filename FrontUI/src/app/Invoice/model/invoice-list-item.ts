import { ISearchable } from 'src/app/common/ISearchable';
import { Currency } from 'src/app/user-settings/model/currency';

import { Client } from '../../client/model/client';
import { InvoiceStatus } from './InvoiceStatus';


export class InvoiceListItem implements ISearchable {

        id: number;
        identifier: string;
        date: Date;
        dueDate: Date;
        client: Client;
        totalTTc: number;
        status: InvoiceStatus;
        currency: Currency;

        constructor(id: number, identifier: string, client: Client, date: Date, dueDate: Date, totalTTC: number,status:InvoiceStatus,currency: Currency) {
                this.id = id;
                this.identifier = identifier;
                this.date = date;
                this.dueDate = dueDate;
                this.client = client;
                this.totalTTc = totalTTC;
                this.status = status;
                this.currency = currency
        }
}


