import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ErrorPageComponent } from './error-page.component';
import { MaterialModule } from 'src/app/material.module';
import { RouterModule } from '@angular/router';



@NgModule({
  declarations: [ErrorPageComponent],
  imports: [
    RouterModule.forChild(
      [
        {path: '', component: ErrorPageComponent},
      ]
  ),
    CommonModule,
    MaterialModule
  ],
  exports: [ErrorPageComponent]
})
export class ErrorModule { }
