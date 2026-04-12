import { TestBed } from '@angular/core/testing';

import { StargateApiService } from './stargate-api.service';

describe('StargateApiService', () => {
  let service: StargateApiService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(StargateApiService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
