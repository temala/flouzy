import { Component, Inject, Optional } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { CompanyService } from '../services/company.service';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Company } from '../model/company';
import { CompanyEventsService } from '../services/company-events.service';

@Component({
  selector: 'app-company-update',
  templateUrl: './company-update.component.html',
  styleUrls: ['./company-update.component.scss']
})
export class CompanyUpdateComponent {
  companyForm: UntypedFormGroup = new UntypedFormGroup({});

  constructor(
    @Optional() public dialogRef: MatDialogRef<CompanyUpdateComponent>,
    private formBuilder: UntypedFormBuilder,
    private companyService: CompanyService,
    private companyEventsService: CompanyEventsService,
    @Optional() @Inject(MAT_DIALOG_DATA) public data?: Company) { }

  ngOnInit(): void {
    this.companyForm = this.formBuilder.group({
      id: [null],
      email: ['', [Validators.email]],
      telephone: [''],
      companyName: ['', [Validators.required]],
      siret: [''],
      tva: [''],
      title: [''],
      address: [''],
      postalCode: [''],
      town: [''],
      country: [''],
      companyLogo: ['']
    });
    if (this.data) {
      this.companyForm = this.formBuilder.group({
        id: [this.data.id],
        email: [this.data.email, [Validators.email]],
        telephone: [this.data.telephone],
        companyName: [this.data.companyName, [Validators.required]],
        siret: [this.data.siret],
        tva: [this.data.tva],
        title: [this.data.title],
        address: [this.data.address],
        postalCode: [this.data.postalCode],
        town: [this.data.town],
        country: [this.data.country],
        companyLogo: [this.data.logo]
      });
    }
  }

  UpdateCompany(form: UntypedFormGroup) {
    var company = {
      id: form.value.id,
      email: form.value.email,
      telephone: form.value.telephone,
      companyName: form.value.companyName,
      siret: form.value.siret,
      tva: form.value.tva,
      title: form.value.title,
      address: form.value.address,
      postalCode: form.value.postalCode,
      town: form.value.town,
      country: form.value.country,
      logo: form.value.companyLogo
    };
    this.companyService.Update(company).subscribe(result => {
      this.companyEventsService.CompanyUpdated.emit(result);
      this.dialogRef.close();
    });;

  }
}
