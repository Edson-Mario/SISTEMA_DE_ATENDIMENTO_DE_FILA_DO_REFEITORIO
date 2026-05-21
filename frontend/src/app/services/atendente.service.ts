import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface Atendente {
  idAtendente: number;
  idUtilizador: number;
  nomeUtilizador: string;
  emailUtilizador: string;
  turno?: string;
  estado: string;
}

export interface CreateAtendenteComUtilizador {
  nome: string;
  email: string;
  senha: string;
  telefone?: string;
  turno?: string;
}

@Injectable({ providedIn: 'root' })
export class AtendenteService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/atendentes`;

  getAll(): Observable<Atendente[]> {
    return this.http.get<Atendente[]>(this.apiUrl);
  }

  getAtivos(): Observable<Atendente[]> {
    return this.http.get<Atendente[]>(`${this.apiUrl}/ativos`);
  }

  getById(id: number): Observable<Atendente> {
    return this.http.get<Atendente>(`${this.apiUrl}/${id}`);
  }

  create(data: { idUtilizador: number; turno?: string }): Observable<Atendente> {
    return this.http.post<Atendente>(this.apiUrl, data);
  }

  createWithUser(data: CreateAtendenteComUtilizador): Observable<Atendente> {
    return this.http.post<Atendente>(`${this.apiUrl}/criar-com-utilizador`, data);
  }

  update(id: number, data: Partial<Atendente>): Observable<Atendente> {
    return this.http.put<Atendente>(`${this.apiUrl}/${id}`, data);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
