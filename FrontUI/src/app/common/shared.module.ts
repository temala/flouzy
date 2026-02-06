import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CustomDropdownComponent } from './custom-dropdown/custom-dropdown.component';
import { MaterialModule } from '../material.module';

@NgModule({
  declarations: [CustomDropdownComponent],
  imports: [MaterialModule,CommonModule],
  exports: [CustomDropdownComponent]
})
export class SharedModule { }
