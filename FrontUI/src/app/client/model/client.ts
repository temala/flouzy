import { ISearchable } from './../../common/ISearchable';

export class Client implements ISearchable {

        constructor(id: number, name: string, userCompanyId:number) {
                this.id = id;
                this.name = name;
                this.userCompanyId=userCompanyId;
        }

        id: number;
        name: string;
        contactName: string = "";
        email: string = "";
        telephone: string = "";
        companyName: string = "";
        siret: string = "";
        tva: string = "";
        title: string = "";
        address: string = "";
        postalCode: string = "";
        town: string = "";
        country: string = "";
        userCompanyId:number;
}
