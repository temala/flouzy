export class Company  {
        constructor(
                id: number,
                email: string,
                telephone: string,
                companyName: string,
                siret: string,
                tva: string,
                title: string,
                address: string,
                postalCode: string,
                town: string,
                country: string,
                companyLogo: string
        ) {
                this.id = id;
                this.email = email;
                this.telephone = telephone;
                this.companyName = companyName;
                this.siret = siret;
                this.tva = tva;
                this.title = title;
                this.address = address;
                this.postalCode = postalCode;
                this.town = town;
                this.country = country;
                this.logo = companyLogo; 
        }
              
        id:number;
        email: string;
        telephone: string;
        companyName: string;
        siret: string;
        tva: string;
        title: string;
        address: string;
        postalCode: string;
        town: string;
        country: string;
        logo: string;
}
