import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { UserSettingsMapper } from './mapper/user-settings-mapper.service';
import { UserSettingsUpdateComponent as UserSettingsUpdateComponent } from './user-settings-update/user-settings-update.component';
import { SharedModule } from '../common/shared.module';
import { MaterialModule } from '../material.module';
import { FlexLayoutModule } from '@angular/flex-layout';
import { CurrenciesMapper } from './mapper/currency-mapper.service';


@NgModule({
  declarations: [
    UserSettingsUpdateComponent
  ],
  imports: [
    FlexLayoutModule,
    CommonModule,
    MaterialModule,
    RouterModule,
    SharedModule
  ],
  providers: [UserSettingsMapper, CurrenciesMapper]
})
export class UserSettingsModule { }
