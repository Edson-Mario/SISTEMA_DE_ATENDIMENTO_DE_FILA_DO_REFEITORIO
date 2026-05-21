import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface Fila {
  idFila: number;
  senha: string;
  status: string;
  dataEntrada: string;
  horaChamada?: string;
  horaAtendimento?: string;
  idCliente: number;
  nomeCliente: string;
  idRefeicao: number;
  nomeRefeicao: string;
  descricaoRefeicao?: string;
  precoRefeicao: number;
  quantidadeRefeicao: number;
  idAtendente?: number;
  nomeAtendente?: string;
}

export interface CreateFilaDto {
  idRefeicao: number;
  descricaoPedido?: string;
}

@Injectable({ providedIn: 'root' })
export class FilaService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/fila`;

  getAll(): Observable<Fila[]> {
    return this.http.get<Fila[]>(this.apiUrl);
  }

  getAtivas(): Observable<Fila[]> {
    return this.http.get<Fila[]>(`${this.apiUrl}/ativas`);
  }

  getByStatus(status: string): Observable<Fila[]> {
    return this.http.get<Fila[]>(`${this.apiUrl}/status/${status}`);
  }

  getById(id: number): Observable<Fila> {
    return this.http.get<Fila>(`${this.apiUrl}/${id}`);
  }

  getByCliente(idCliente: number): Observable<Fila[]> {
    return this.http.get<Fila[]>(`${this.apiUrl}/cliente/${idCliente}`);
  }

  create(data: CreateFilaDto): Observable<Fila> {
    return this.http.post<Fila>(this.apiUrl, data);
  }

  chamarSenha(id: number, data: { idUtilizador: number }): Observable<Fila> {
    return this.http.put<Fila>(`${this.apiUrl}/${id}/chamar`, data);
  }

  confirmarAtendimento(id: number): Observable<Fila> {
    return this.http.put<Fila>(`${this.apiUrl}/${id}/confirmar`, {});
  }

  cancelar(id: number): Observable<Fila> {
    return this.http.put<Fila>(`${this.apiUrl}/${id}/cancelar`, {});
  }
}
