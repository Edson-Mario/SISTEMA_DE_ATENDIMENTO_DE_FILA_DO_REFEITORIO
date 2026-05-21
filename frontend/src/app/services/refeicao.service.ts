import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface Refeicao {
  idRefeicao: number;
  nome: string;
  descricao: string;
  preco: number;
  quantidade: number;
  disponibilidade: boolean;
}

@Injectable({ providedIn: 'root' })
export class RefeicaoService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/refeicoes`;

  getAll(): Observable<Refeicao[]> {
    return this.http.get<Refeicao[]>(this.apiUrl);
  }

  getDisponiveis(): Observable<Refeicao[]> {
    return this.http.get<Refeicao[]>(`${this.apiUrl}/disponiveis`);
  }

  getById(id: number): Observable<Refeicao> {
    return this.http.get<Refeicao>(`${this.apiUrl}/${id}`);
  }

  create(data: Partial<Refeicao>): Observable<Refeicao> {
    return this.http.post<Refeicao>(this.apiUrl, data);
  }

  update(id: number, data: Partial<Refeicao>): Observable<Refeicao> {
    return this.http.put<Refeicao>(`${this.apiUrl}/${id}`, data);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
