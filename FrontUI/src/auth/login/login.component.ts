import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

import { AuthService } from '../auth.service';
import { LoadingService } from 'src/app/loading/service/loading.service';


@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent implements OnInit {


  constructor(private authService: AuthService,
    private activatedRoute: ActivatedRoute,
    private router: Router,
    private loadingService: LoadingService) {
     }

  ngOnInit(): void {
    this.loadingService.show();
    this.activatedRoute.url.subscribe(urlSegments => {
      const currentPath = urlSegments.map(segment => segment.path).join('/');
      if (currentPath === 'login-callback') {
        this.processLoginCallback();
      } else {
       this.goToAuthtorityLoginPage();
      }
      this.loadingService.hide();
    });
  }

  goToAuthtorityLoginPage() {
    if (!this.authService.isLoggedIn()) {
      this.authService.login();
    } else {
      this.router.navigateByUrl('/');
    }
  }

  private async processLoginCallback() {

  }

}

interface INavigationState {
  ["returnUrl"]: string;
}
