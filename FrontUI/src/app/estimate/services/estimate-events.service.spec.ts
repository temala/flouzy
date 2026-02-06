import { TestBed } from '@angular/core/testing';

import { EstimateEventsService as EstimateEventsService } from './estimate-events.service';

describe('InvoiceEventsService', () => {
  let service: EstimateEventsService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(EstimateEventsService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
