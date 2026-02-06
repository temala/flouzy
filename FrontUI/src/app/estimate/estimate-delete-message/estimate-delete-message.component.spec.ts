import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EstimateDeleteMessageComponent } from './estimate-delete-message.component';

describe('InvoiceDeleteMessageComponent', () => {
  let component: EstimateDeleteMessageComponent;
  let fixture: ComponentFixture<EstimateDeleteMessageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ EstimateDeleteMessageComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(EstimateDeleteMessageComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
