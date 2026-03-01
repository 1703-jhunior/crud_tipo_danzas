import { TestBed } from '@angular/core/testing';
import { DanzaTipoService } from './danza-tipo.service';

describe('DanzaTipoService', () => {
  let service: DanzaTipoService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(DanzaTipoService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});