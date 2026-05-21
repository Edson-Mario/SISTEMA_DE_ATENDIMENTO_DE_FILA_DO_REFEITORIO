import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface Utilizador {
  idUtilizador: number;
  nome: string;
  email: string;
  telefone?: string;
  tipoUsuario: string;
  idioma: string;
  tema: string;
  dataCriacao: string;
}

@Injectable({ providedIn: 'root' })
export class UtilizadorService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/utilizadores`;

  getAll(): Observable<Utilizador[]> {
    return this.http.get<Utilizador[]>(this.apiUrl);
  }

  getById(id: number): Observable<Utilizador> {
    return this.http.get<Utilizador>(`${this.apiUrl}/${id}`);
  }

  getByTipo(tipo: string): Observable<Utilizador[]> {
    return this.http.get<Utilizador[]>(`${this.apiUrl}/tipo/${tipo}`);
  }

  update(id: number, data: Partial<Utilizador>): Observable<Utilizador> {
    return this.http.put<Utilizador>(`${this.apiUrl}/${id}`, data);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
