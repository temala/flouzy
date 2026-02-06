import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { AuthConfig } from 'angular-oauth2-oidc';
import { firstValueFrom } from 'rxjs';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root',
})
export class AuthConfigService {
  private config: AuthConfig = new AuthConfig;

  constructor(private http: HttpClient) { }

  public async loadConfig(): Promise<void> {
    const data = await firstValueFrom(
      this.http.get<any>(environment.baseURL + '/_configuration/' + environment.clientid)
    );

    this.config = {
      clientId: data.client_id,
      issuer: data.authority,
      redirectUri: data.redirect_uri,
      postLogoutRedirectUri: data.post_logout_redirect_uri,
      scope: data.scope,
      responseType: "code",
      showDebugInformation: true,
      requireHttps: false
    };
  }

  getConfig(): AuthConfig {
    return this.config;
  }
}
