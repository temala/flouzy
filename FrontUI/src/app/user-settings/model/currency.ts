export class Currency {

    constructor(id: number, code: string, name: string, symbol: string) {
        this.id = id;
        this.code = code;
        this.name = name;
        this.symbol = symbol;
    }
    id: number;
    code: string = "";
    name: string = "";
    symbol: string = "";
}
