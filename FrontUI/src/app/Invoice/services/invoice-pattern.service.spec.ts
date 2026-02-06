import { TestBed } from '@angular/core/testing';

import { InvoicePatternService } from './invoice-pattern.service';

describe('InvoicePatternService', () => {
  let service: InvoicePatternService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(InvoicePatternService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
