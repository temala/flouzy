import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EstimateUpdateComponent } from './estimate-update.component';

describe('InvoiceUpdateComponent', () => {
  let component: EstimateUpdateComponent;
  let fixture: ComponentFixture<EstimateUpdateComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ EstimateUpdateComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(EstimateUpdateComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
