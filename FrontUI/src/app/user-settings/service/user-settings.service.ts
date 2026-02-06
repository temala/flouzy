import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject } from 'rxjs';
import { tap } from 'rxjs/operators';
import { environment } from 'src/environments/environment';
import { UserSettingsMapper } from '../mapper/user-settings-mapper.service';
import { UserSettings } from '../model/user-settings';

@Injectable({
  providedIn: 'root'
})
export class UserSettingsService {
  private userSettingsSubject = new BehaviorSubject<UserSettings | null>(null);
  userSettings$ = this.userSettingsSubject.asObservable();

  constructor(private http: HttpClient, private mapper: UserSettingsMapper) {
    const storedSettings = localStorage.getItem('userSettings');
    if (storedSettings) {
      this.userSettingsSubject.next(JSON.parse(storedSettings));
    }
  }

  fetchUserSettings(): Observable<UserSettings> {
    return this.http.get<UserSettings>(`${environment.apiURL}/userSettings`).pipe(
      tap(response => {
        const mappedSettings = this.mapper.Map(response);
        this.userSettingsSubject.next(mappedSettings);

        localStorage.setItem('userSettings', JSON.stringify(mappedSettings));
      })
    );
  }

  updateUserSettings(settings: UserSettings) {
    const command = {
      preferredLanguage: settings.preferredLanguage,
      currencyId: settings.currency?.id
    };
    return this.http.put<UserSettings>(`${environment.apiURL}/userSettings`, command).pipe(
      tap(response => {
        const mappedSettings = this.mapper.Map(response);
        this.userSettingsSubject.next(mappedSettings);

        localStorage.setItem('userSettings', JSON.stringify(mappedSettings));
      })
    );
  }

  createUserSettings(settings: UserSettings) {
    const command = {
      preferredLanguage: settings.preferredLanguage,
      currencyId: settings.currency?.id
    };
    return this.http.post<UserSettings>(`${environment.apiURL}/userSettings`, command).pipe(
      tap(response => {
        const mappedSettings = this.mapper.Map(response);
        this.userSettingsSubject.next(mappedSettings);

        localStorage.setItem('userSettings', JSON.stringify(mappedSettings));
      })
    );
  }

  getUserSetting(): UserSettings | null {
    return this.userSettingsSubject.getValue();
  }

  getUserCompnayId(): number {
    return this.userSettingsSubject.getValue()?.defaultUserCompanyId || -1;
  }
}
