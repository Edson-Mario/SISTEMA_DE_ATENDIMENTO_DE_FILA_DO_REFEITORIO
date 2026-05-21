import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Fila } from './fila.service';

export interface DashboardData {
  totalSenhasHoje: number;
  senhasAguardando: number;
  senhasChamadas: number;
  senhasAtendidas: number;
  totalClientes: number;
  totalAtendentes: number;
  totalRefeicoes: number;
  ultimasSenhas: Fila[];
}

export interface Relatorio {
  idRelatorio: number;
  tipo: string;
  dataGeracao: string;
  formato: string;
  idAdmin: number;
  nomeAdmin: string;
}

@Injectable({ providedIn: 'root' })
export class RelatorioService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/relatorios`;

  getAll(): Observable<Relatorio[]> {
    return this.http.get<Relatorio[]>(this.apiUrl);
  }

  getDashboard(): Observable<DashboardData> {
    return this.http.get<DashboardData>(`${this.apiUrl}/dashboard`);
  }

  exportCsv(): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/export/csv`, { responseType: 'blob' });
  }

  exportPdf(): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/export/pdf`, { responseType: 'blob' });
  }
}
