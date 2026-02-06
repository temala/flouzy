import { Injectable } from '@angular/core';

import { UserSettings } from '../model/user-settings';


@Injectable()
export class UserSettingsMapper {

  Map(response: any): UserSettings {

    let result: UserSettings = {
      id: response.id,
      preferredLanguage: response.preferredLanguage,
      currency: response.currency,
      defaultUserCompanyId: response.defaultUserCompanyId
    };

    return result;
  }

}
