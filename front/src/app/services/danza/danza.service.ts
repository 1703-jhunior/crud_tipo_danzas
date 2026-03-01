import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { DanzaDto } from '../../models/danza/DanzaDto.model';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class DanzaService {

  http = inject(HttpClient);
  private apiUrl = 'https://localhost:7000/api/danza';

  constructor() { }

  getAll(): Observable<DanzaDto[]> {
    return this.http.get<DanzaDto[]>(this.apiUrl);
  }

  create(data: DanzaDto): Observable<DanzaDto> {
    return this.http.post<DanzaDto>(this.apiUrl, data);
  }

  update(id: number, data: DanzaDto): Observable<DanzaDto> {
    return this.http.put<DanzaDto>(this.apiUrl, data);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}