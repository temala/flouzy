import { Component } from '@angular/core';
import { AuthService } from '../auth.service';

@Component({
  selector: 'user-info',
  templateUrl: './user.component.html',
  styleUrls: ['./user.component.scss']
})
export class UserComponent {
  public isAuthenticated?: boolean;
  public userName;

  constructor(private authorizeService: AuthService) { }

  async ngOnInit() {
    this.isAuthenticated = this.authorizeService.isLoggedIn();
    //this.userName= this.authorizeService.identityClaims;
  }
}
