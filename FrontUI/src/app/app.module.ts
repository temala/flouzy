import { DragDropModule } from '@angular/cdk/drag-drop';
import { HTTP_INTERCEPTORS, HttpClient, HttpClientModule } from '@angular/common/http';
import { APP_INITIALIZER, NgModule } from '@angular/core';
import { FlexLayoutModule } from '@angular/flex-layout';
import { BrowserModule } from '@angular/platform-browser';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { OAuthModule } from 'angular-oauth2-oidc';
import { AuthorizeInterceptor } from 'src/auth/auth.interceptor';
import { AuthModule } from 'src/auth/auth.module';
import { AuthService } from 'src/auth/auth.service';
import { AppHeaderComponent } from './app-header/app-header.component';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { ClientModule } from './client/client.module';
import { CompanyModule } from './company/company.module';
import { MaterialModule } from './material.module';
import { CraModule } from './cra/cra.module';
import { LanguageInterceptor } from './language-interceptor';
import { LoadingComponent } from './loading/component/loading.component';
import { LoadingInterceptor } from './loading/service/loading-interceptor';
import { MissionModule } from './mission/mission.module';
import { NavigationMenuComponent } from './navigation-menu/navigation-menu.component';
import { UserSettingsModule } from './user-settings/user-settings.module';
import { AuthConfigService } from 'src/auth/auth-config.service';
import { EstimateModule } from './estimate/estimate.module';
import { InvoiceModule } from './Invoice/invoice.module';
import { HttpErrorInterceptor } from '../error/interceptor/http-error.service';
import { ErrorModule } from 'src/error/error.module';

export function initializeApp(authConfigService: AuthConfigService, authorizeService: AuthService) {
  return async (): Promise<void> => {
    try{
      await authConfigService.loadConfig();
      await authorizeService.initAuth();
    }
    catch
    {
      authorizeService.failedToLoadConfig=true;
    }
  };
}

@NgModule({
  declarations: [
    AppComponent,
    NavigationMenuComponent,
    AppHeaderComponent,
    LoadingComponent
  ],
  imports: [
    OAuthModule.forRoot({
      resourceServer: {
        allowedUrls: ['http://localhost:5000/api'],
        sendAccessToken: true,
      }
    }),
    FlexLayoutModule,
    BrowserModule,
    AppRoutingModule,
    BrowserAnimationsModule,
    HttpClientModule,
    ClientModule,
    MissionModule,
    CraModule,
    InvoiceModule,
    EstimateModule,
    UserSettingsModule,
    MaterialModule,
    CompanyModule,
    DragDropModule,
    AuthModule,
    ErrorModule,
  ],
  providers: [
    HttpClient,
    { provide: HTTP_INTERCEPTORS, useClass: AuthorizeInterceptor, multi: true },
    { provide: HTTP_INTERCEPTORS, useClass: LanguageInterceptor, multi: true },
    { provide: HTTP_INTERCEPTORS, useClass: LoadingInterceptor, multi: true },
    { provide: HTTP_INTERCEPTORS, useClass: HttpErrorInterceptor, multi: true },
    {
      provide: APP_INITIALIZER,
      useFactory: initializeApp,
      deps: [AuthConfigService, AuthService],
      multi: true
    }
  ],
  bootstrap: [AppComponent]
})
export class AppModule {
  constructor() {

  }
}
