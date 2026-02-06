import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from 'src/auth/auth.service';

import { Menu } from './client/model/menu';
import { LoadingService } from './loading/service/loading.service';
import { UserSettingsService } from './user-settings/service/user-settings.service';


@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent {
  isAuthenticated = false;
  title = 'Floozy';
  loading = true;

  opened = true;

  constructor(public authorizeService: AuthService, private userSettingsService: UserSettingsService,private router: Router,private loadingService: LoadingService) {
    this.loadingService.show();
   }

  ngOnInit(): void {
    if (this.authorizeService.isLoggedIn()) {
      this.isAuthenticated = true;
      this.userSettingsService.fetchUserSettings().subscribe();
    }
    else if(this.authorizeService.failedToLoadConfig){
      this.router.navigate(['/error'], { queryParams: { reason: 'identityServerOffline' } });
    }
    else {
      this.router.navigate(['/authentication']);
    }
    this.loading = false;
    this.loadingService.hide()
}

  toggle(): void {
    this.opened = !this.opened;
  }

menu: Menu = [
  {
    title: $localize`Home`,
    icon: 'home',
    link: '/home',
  },
  {
    title: $localize`Company`,
    icon: 'business',
    link: '/company',
  },
  {
    title: $localize`Clients`,
    icon: 'account_circle',
    link: '/client',
  },
  {
    title: $localize`Missions`,
    icon: 'work',
    link: '/mission',
  },
  {
    title: $localize`Invoices`,
    icon: 'receipt',
    link: '/invoice',
  },
  {
    title: $localize`Estimates`,
    icon: 'assignment',
    link: '/estimate',
  },
  {
    title: $localize`C.R.A`,
    icon: 'calendar_today',
    link: '/cra',
  },
  {
    title: $localize`User Settings`,
    icon: 'settings',
    link: '/userSettings',
  },
];
}
