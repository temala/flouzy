import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LoginComponent } from './login/login.component';
import { RouterModule } from '@angular/router';
import { LogoutComponent } from './logout/logout.component';
import { UserComponent } from './user/user.component';
import { MaterialModule } from 'src/app/material.module';



@NgModule({
  declarations: [LoginComponent,LogoutComponent, UserComponent],

  imports: [
    RouterModule.forChild(
      [
        {path: "login", component: LoginComponent},
        {path: "login-callback", component: LoginComponent},
        {path: "logout", component: LogoutComponent},
        {path: "login-callback", component: LogoutComponent},
        { path: '', redirectTo: 'login', pathMatch: 'full' }
      ]
  ),
    CommonModule,
    MaterialModule
  ],
  exports: [UserComponent, LoginComponent, LogoutComponent]
})
export class AuthModule { }
