import { Component, EventEmitter, Output } from '@angular/core';

@Component({
  selector: 'app-header',
  templateUrl: './app-header.component.html',
  styleUrls: ['./app-header.component.scss']
})
export class AppHeaderComponent{

  @Output() menuToggled = new EventEmitter<boolean>();

  user: string = '';

  logout(): void {
    console.log('Logged out');
  }

}
