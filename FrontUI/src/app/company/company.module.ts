import { CommonModule } from "@angular/common";
import { NgModule } from "@angular/core";
import { RouterModule } from "@angular/router";
import { MaterialModule } from "src/app/material.module";
import { CompanyDetailsComponent } from "./company-details/company-details.component";
import { CompanyMapper } from "./mapper/company.mapper.service";
import { CompanyAddComponent } from "./company-add/company-add.component";
import { CompanyLogoUploadComponent } from "./company-logo-upload/company-logo-upload.component";
import { FlexLayoutModule } from "@angular/flex-layout";
import { CompanyUpdateComponent } from './company-update/company-update.component';

@NgModule({
  declarations: [
    CompanyDetailsComponent,
    CompanyAddComponent,
    CompanyLogoUploadComponent,
    CompanyUpdateComponent
  ],
  imports: [
    FlexLayoutModule,
    CommonModule,
    MaterialModule,
    RouterModule,
  ],
  providers: [CompanyMapper]
})
export class CompanyModule { }
