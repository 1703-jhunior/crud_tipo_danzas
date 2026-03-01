import { TestBed } from '@angular/core/testing';
import { DanzaService } from './danza.service';

describe('DanzaService', () => {
  let service: DanzaService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(DanzaService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});