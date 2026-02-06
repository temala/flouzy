// company-create.component.ts
import { Component, Inject } from '@angular/core';
import { CompanyService } from '../services/company.service';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Company } from '../model/company';
import { CompanyEventsService } from '../services/company-events.service';

@Component({
  selector: 'app-company-details',
  templateUrl: './company-logo-upload.component.html',
  styleUrls: ['./company-logo-upload.component.scss']
})
export class CompanyLogoUploadComponent {
  
  constructor(
    public dialogRef: MatDialogRef<CompanyLogoUploadComponent>,private companyService: CompanyService,private companyEventsService:CompanyEventsService,@Inject(MAT_DIALOG_DATA) public company:Company){
    this.defaultLogoUrl = company.logo;
  }
  selectedFile?: File;
  loading = false;
  defaultLogoUrl?: string;
  selectedFileUrl?: string;


  onFileSelected(event): void {
    this.selectedFile = event.target.files[0];
    if (this.selectedFile) {
      const reader = new FileReader();
      reader.onload = (e: any) => {
        this.selectedFileUrl = e.target.result;
      };
      reader.readAsDataURL(this.selectedFile);
    }
  }

  onUpload(): void {
    if (this.selectedFile) {
      this.loading = true;
      const id = this.company.id.toString();
      this.companyService.UploadPhoto(this.selectedFile,id).subscribe(
      result => {
        this.selectedFileUrl = result.logo;
        this.company.logo = this.selectedFileUrl!;
        this.companyService.Update(this.company).subscribe(_ => {
          this.loading = false;
          this.companyEventsService.CompanyLogoUpdated.emit(this.selectedFileUrl);
          this.dialogRef.close();
        });
      },
      error => {
        console.log(error);
        this.loading = false;
      });
    }
  }
}
