import { CraMapper } from './mappers/cra-mapper.service';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CraDetailsEmptyComponent } from './cra-details-empty/cra-details-empty.component';
import { CraDetailsComponent } from './cra-details/cra-details.component';
import { CraListComponent } from './cra-list/cra-list.component';
import { CraAddComponent } from './cra-add/cra-add.component';
import { MaterialModule } from '../material.module';
import { craPeriodPipe } from './pipes/cra-period.pipe';
import { CraDeleteMessageComponent } from './cra-delete-message/cra-delete-message.component';
import { craDaysCount } from './pipes/cra-days-count.pipe';
import { SharedModule } from '../common/shared.module';
import { FlexLayoutModule } from '@angular/flex-layout';



@NgModule({
  declarations: [
    CraDetailsEmptyComponent,
    CraDetailsComponent,
    CraListComponent,
    CraAddComponent,
    craPeriodPipe,
    craDaysCount,
    CraDeleteMessageComponent
    ],

  imports: [
    FlexLayoutModule,
    CommonModule,
    MaterialModule,
    SharedModule
  ],
  providers: [CraMapper]
})
export class CraModule { }
