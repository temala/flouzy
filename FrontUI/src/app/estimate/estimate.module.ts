import { CommonModule } from '@angular/common';
import { CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { FlexLayoutModule } from '@angular/flex-layout';
import { RouterModule } from '@angular/router';

import { SharedModule } from '../common/shared.module';
import { MaterialModule } from '../material.module';
import { EstimateDeleteMessageComponent } from './estimate-delete-message/estimate-delete-message.component';
import { EstimateDetailsEmptyComponent } from './estimate-details-empty/estimate-details-empty.component';
import { EstimateDetailsComponent } from './estimate-details/estimate-details.component';
import { EstimateListComponent } from './estimate-list/estimate-list.component';
import { EstimateUpdateComponent } from './estimate-update/estimate-update.component';
import { EstimateMapper } from './mappers/estimate-mapper.service';
import { InvoiceLineComponent } from '../Invoice/invoice-line/invoice-line.component';
import { DaysAgoPipe } from '../Invoice/pipes/days-ago.pipe';
import { EstimateAddComponent } from './estimate-add/estimate-add.component';
import { invoiceStatusPipe } from '../Invoice/pipes/invoice-status.pipe';
import { invoiceDuedatePipe } from '../Invoice/pipes/invoice-duedate.pipe';
import { InvoiceModule } from '../Invoice/invoice.module';


@NgModule({
  declarations: [
    EstimateListComponent,
    EstimateDetailsComponent,
    EstimateDetailsEmptyComponent,
    EstimateAddComponent,
    EstimateUpdateComponent,
    EstimateDeleteMessageComponent,
  ],
  imports: [
    FlexLayoutModule,
    CommonModule,
    MaterialModule,
    RouterModule,
    SharedModule,
    InvoiceModule
  ],
  providers: [EstimateMapper],
})
export class EstimateModule { }
