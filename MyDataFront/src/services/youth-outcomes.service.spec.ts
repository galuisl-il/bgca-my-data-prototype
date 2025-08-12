import { TestBed } from '@angular/core/testing';

import { YouthOutcomesService } from './youth-outcomes.service';

describe('YouthOutcomesService', () => {
  let service: YouthOutcomesService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(YouthOutcomesService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
