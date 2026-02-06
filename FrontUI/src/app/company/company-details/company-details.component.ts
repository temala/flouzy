import { Component, Optional } from '@angular/core';
import { CompanyService } from '../services/company.service';
import { Company } from '../model/company';
import { MatDialog } from '@angular/material/dialog';
import { CompanyLogoUploadComponent } from '../company-logo-upload/company-logo-upload.component';
import { Router } from '@angular/router';
import { CompanyEventsService } from '../services/company-events.service';
import { CompanyUpdateComponent } from '../company-update/company-update.component';
import { UserSettingsService } from 'src/app/user-settings/service/user-settings.service';

@Component({
  selector: 'app-company-details',
  templateUrl: './company-details.component.html',
  styleUrls: ['./company-details.component.scss']
})
export class CompanyDetailsComponent {

  constructor(@Optional() public addCompanyDialog: MatDialog,private userSettingsService:UserSettingsService, private companyService: CompanyService,private router: Router,eventsServices:CompanyEventsService){
    eventsServices.CompanyUpdated.subscribe(result=>this.company = result);
    eventsServices.CompanyLogoUpdated.subscribe(result=>{
    if(this.company?.logo){
      this.company!.logo=result;
    }
    });
  }
  public company?: Company;

  ngOnInit(): void {
    this.companyService.getCompany(this.userSettingsService.getUserCompnayId()).subscribe(data => this.company = data,
    _ => this.router.navigate(['/company/create-company']));
  }

  EditLogo() {
    this.addCompanyDialog.open(CompanyLogoUploadComponent, {
      width: '70vw',
      maxWidth: '100vw',
      maxHeight: '100vh',
      panelClass: 'custom-dialog-box',
      data: this.company
    });
  }

  onEdit() {
    this.addCompanyDialog.open(CompanyUpdateComponent, {
      width: '50vw',
      maxWidth: '100vw',
      maxHeight: '100vh',
      panelClass: 'custom-dialog-box',
      data: this.company
    });
  }
}
