import { ISearchable } from 'src/app/common/ISearchable';

import { Client } from '../../client/model/client';
import { Currency } from 'src/app/user-settings/model/currency';


export class EstimateListItem implements ISearchable {

        id: number;
        date: Date| null;
        client: Client;
        totalTTc: number;
        currency: Currency;
        constructor(id: number, client: Client, totalTTC: number, currency:Currency, date: Date| null) {
                this.id = id;
                this.date = date;
                this.client = client;
                this.totalTTc = totalTTC;
                this.currency=currency;
        }
}


