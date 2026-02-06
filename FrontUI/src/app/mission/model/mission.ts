import { Product } from 'src/app/Invoice/model/product';

import { Client } from './../../client/model/client';

export class Mission extends Product {

        constructor(id: string, name: string) {
                super();

                this.id = id;
                this.name = name;
        }

        client!:Client;
        userCompanyId!:number;
}
