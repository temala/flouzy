import { Currency } from "./currency";

export class UserSettings {

        constructor(id: number, preferredLanguage: string, currency: Currency) {
                this.id = id;
                this.preferredLanguage = preferredLanguage;
                this.currency = currency;
        }
        id?: number;
        preferredLanguage: string = "";
        currency: Currency;
        defaultUserCompanyId:number=-1;
}
