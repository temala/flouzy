import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CurrencyMismatchDialogComponent } from './currency-mismatch-dialog.component';

describe('CurrencyMismatchDialogComponent', () => {
  let component: CurrencyMismatchDialogComponent;
  let fixture: ComponentFixture<CurrencyMismatchDialogComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [CurrencyMismatchDialogComponent]
    });
    fixture = TestBed.createComponent(CurrencyMismatchDialogComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
