import { Component } from '@angular/core';
import { ActivatedRoute } from '@angular/router';

import { AuthService } from '../auth.service';

@Component({
  selector: 'app-logout',
  templateUrl: './logout.component.html',
  styleUrls: ['./logout.component.scss']
})
export class LogoutComponent {
  constructor(private authService: AuthService,
    private activatedRoute: ActivatedRoute) { }

  ngOnInit(): void {
    this.activatedRoute.url.subscribe(urlSegments => {
      const currentPath = urlSegments.map(segment => segment.path).join('/');
      if (currentPath === 'logout-callback') {
        this.processLogoutCallback();
      } else {
        this.processLogout();
      }
    });
  }
  processLogout() {
    this.authService.logout();
  }

  private async processLogoutCallback(): Promise<void> {
  }

}
