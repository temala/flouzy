import { HttpInterceptor, HttpRequest, HttpHandler, HttpEvent } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { UserSettingsService } from "./user-settings/service/user-settings.service";

@Injectable()
export class LanguageInterceptor implements HttpInterceptor {
  constructor(private userSettingsService: UserSettingsService) { }


  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    const lang = this.userSettingsService.getUserSetting()?.preferredLanguage || 'en-US';
    const clonedRequest = request.clone({
      setHeaders: { 'Accept-Language': lang }
    });
    return next.handle(clonedRequest);
  }
}