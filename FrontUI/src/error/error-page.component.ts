
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { debug } from 'console';

@Component({
  selector: 'app-error-page',
  templateUrl: './error-page.component.html',
  styleUrls: ['./error-page.component.scss'],
})
export class ErrorPageComponent implements OnInit {
  title: string = 'Oops! Something went wrong';
  message: string = 'An unexpected error has occurred. Please try again later.';
  details: string | null = null;


  constructor(private route: ActivatedRoute,private router: Router) {
  }

  ngOnInit(): void {
    this.details = this.route.snapshot.queryParamMap.get('reason');
  }

  onGoHome() {
    window.location.href = '/';
  }

  onRetry() {
    window.location.href = '/';
  }
}
