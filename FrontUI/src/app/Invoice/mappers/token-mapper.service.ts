import { Injectable } from "@angular/core";
import { Token } from "../model/token";

@Injectable()
export class TokenMapper {

  Map(response: any): Token {

    let result: Token = {
      key:response.key,
      displayName: response.displayName,
    };

    return result;
  }
  
  MapList(serviceRespons: any): Token[] {

    let result: Token[] = [];
    serviceRespons.tokens.forEach((serviceResponsItem: any) => {
      result.push(this.Map(serviceResponsItem));
    });

    return result;
  }
}
