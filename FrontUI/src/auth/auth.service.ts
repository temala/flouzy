import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { AuthConfig, OAuthService } from 'angular-oauth2-oidc';
import { BehaviorSubject, Observable } from 'rxjs';
import { AuthConfigService } from './auth-config.service';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private isDoneLoadingSubject$ = new BehaviorSubject<boolean>(false);
  public isDoneLoading$ = this.isDoneLoadingSubject$.asObservable();
  public failedToLoadConfig: boolean=false;

  constructor(private authConfigService: AuthConfigService,private oauthService: OAuthService) { }

  async initAuth(): Promise<void> {


    const authConfig = this.authConfigService.getConfig();

    this.oauthService.configure(authConfig);
    await this.oauthService.loadDiscoveryDocumentAndTryLogin({ customHashFragment: location.hash });
  }

  login(): void {
    this.oauthService.initImplicitFlow();
  }

  logout(): void {
    this.oauthService.logOut();
  }

  isLoggedIn(): boolean {
    return this.oauthService.hasValidAccessToken();
  }

  get identityClaims() {
    return this.oauthService.getIdentityClaims();
  }

  async getAccessToken() {
    return this.oauthService.getAccessToken();
  }

  getUserInfo(){
    return this.oauthService.getIdentityClaims;
  }
}

@Injectable({
  providedIn: 'root'
})
export class OidcConfigService {
  constructor(private http: HttpClient) { }

  getClientConfiguration(clientId: string): Observable<any> {
    return this.http.get(`_configuration/${clientId}`);
  }
}
