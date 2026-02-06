import { ComponentFixture, TestBed } from '@angular/core/testing';

import { InvoicePatternAddComponent } from './invoice-pattern-add.component';

describe('InvoiceAddComponent', () => {
  let component: InvoicePatternAddComponent;
  let fixture: ComponentFixture<InvoicePatternAddComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ InvoicePatternAddComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(InvoicePatternAddComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
