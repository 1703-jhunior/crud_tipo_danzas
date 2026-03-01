import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { DanzaTipoDto } from '../../models/danza/DanzaTipoDto.model';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class DanzaTipoService {

  http = inject(HttpClient);
  private apiUrl = 'https://localhost:7000/api/danzatipo';

  constructor() { }

  getAll(): Observable<DanzaTipoDto[]> {
    return this.http.get<DanzaTipoDto[]>(this.apiUrl);
  }
}