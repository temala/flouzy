import { ComponentFixture, TestBed } from '@angular/core/testing';

import { InvoiceEmailInfoComponent } from './invoice-email-info.component';

describe('InvoiceReminderComponent', () => {
  let component: InvoiceEmailInfoComponent;
  let fixture: ComponentFixture<InvoiceEmailInfoComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [InvoiceEmailInfoComponent]
    });
    fixture = TestBed.createComponent(InvoiceEmailInfoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
