import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CompanyLogoUploadComponent } from './company-logo-upload.component';

describe('CompanyCreateComponent', () => {
  let component: CompanyLogoUploadComponent;
  let fixture: ComponentFixture<CompanyLogoUploadComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CompanyLogoUploadComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CompanyLogoUploadComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
