import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { FlexLayoutModule } from '@angular/flex-layout';
import { MatChipsModule } from '@angular/material/chips';
import { RouterModule } from '@angular/router';
import { NgxEditorModule } from 'ngx-editor';

import { SharedModule } from '../common/shared.module';
import { MaterialModule } from '../material.module';
import { InvoiceAddComponent } from './invoice-add/invoice-add.component';
import { InvoiceDeleteMessageComponent } from './invoice-delete-message/invoice-delete-message.component';
import { InvoiceDetailsEmptyComponent } from './invoice-details-empty/invoice-details-empty.component';
import { InvoiceDetailsComponent } from './invoice-details/invoice-details.component';
import { InvoiceEmailInfoComponent } from './invoice-email-info/invoice-email-info.component';
import { InvoiceLineComponent } from './invoice-line/invoice-line.component';
import { InvoiceListComponent } from './invoice-list/invoice-list.component';
import { InvoicePatternAddComponent } from './invoice-pattern-add/invoice-pattern-add.component';
import { InvoiceUpdateComponent } from './invoice-update/invoice-update.component';
import { InvoiceMapper } from './mappers/invoice-mapper.service';
import { InvoicePatternMapper } from './mappers/invoice-pattern-mapper.service';
import { MessasgeTemplateMapper } from './mappers/message-template-mapper.service';
import { DaysAgoPipe } from './pipes/days-ago.pipe';
import { invoiceDuedatePipe } from './pipes/invoice-duedate.pipe';
import { invoiceStatusPipe } from './pipes/invoice-status.pipe';
import { invoiceStatusColorPipe } from './pipes/invoice-status-color.pipe';
import { CurrencyMismatchDialogComponent } from './currency-mismatch-dialog/currency-mismatch-dialog.component';
import { SafeHtmlPipe } from './pipes/safe-html.pipe';
import { AddTemplateDialogComponent } from './add-template-dialog/add-template-dialog.component';
import { TokenMapper } from './mappers/token-mapper.service';


@NgModule({
  declarations: [
    InvoiceListComponent,
    InvoiceDetailsComponent,
    InvoiceDetailsEmptyComponent,
    InvoiceAddComponent,
    InvoiceUpdateComponent,
    InvoiceDeleteMessageComponent,
    InvoiceLineComponent,
    invoiceStatusPipe,
    invoiceStatusColorPipe,
    invoiceDuedatePipe,
    DaysAgoPipe,
    InvoicePatternAddComponent,
    CurrencyMismatchDialogComponent,
    InvoicePatternAddComponent,
    InvoiceEmailInfoComponent,
    AddTemplateDialogComponent,
    SafeHtmlPipe
  ],
  imports: [
    FlexLayoutModule,
    CommonModule,
    MaterialModule,
    RouterModule,
    NgxEditorModule,
    MatChipsModule,
    SharedModule
  ],
  exports: [
    InvoiceLineComponent,
    invoiceStatusPipe,
    invoiceDuedatePipe,
    DaysAgoPipe,
  ],
  providers: [InvoiceMapper,InvoicePatternMapper,MessasgeTemplateMapper,TokenMapper]
})
export class InvoiceModule { }
