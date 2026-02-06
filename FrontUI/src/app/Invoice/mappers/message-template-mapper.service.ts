import { Injectable } from "@angular/core";
import { MessageTemplate } from "../model/message-template";

@Injectable()
export class MessasgeTemplateMapper {

  MapMessasgeTemplate(response: any): MessageTemplate {

    let result: MessageTemplate = {
      id:response.id,
      label:response.label,
      pattern: response.pattern,
      generatedPattern: response.generatedPattern
    };

    return result;
  }

  Map(serviceRespons: any): MessageTemplate[] {

    let result: MessageTemplate[] = [];
    serviceRespons.items.forEach((serviceResponsItem: any) => {
      result.push(this.MapMessasgeTemplate(serviceResponsItem));
    });

    return result;
  }
}
