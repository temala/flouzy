import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EstimateDetailsEmptyComponent } from './estimate-details-empty.component';

describe('InvoiceDetailsEmptyComponent', () => {
  let component: EstimateDetailsEmptyComponent;
  let fixture: ComponentFixture<EstimateDetailsEmptyComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ EstimateDetailsEmptyComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(EstimateDetailsEmptyComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
