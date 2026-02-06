export class MessageTemplate  {

    constructor(id: number,label:string, pattern: string,generatedPattern: string) {
            this.id = id;
            this.pattern = pattern;
            this.label = label;
            this.generatedPattern = generatedPattern;
    }

    id: number;
    pattern: string;
    label: string;
    generatedPattern: string;
}
