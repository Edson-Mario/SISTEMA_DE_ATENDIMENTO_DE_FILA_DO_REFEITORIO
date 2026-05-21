import { Component, inject, signal, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FilaService, Fila } from '../../../services/fila.service';
import { AuthService } from '../../../services/auth.service';
import { IdiomaService } from '../../../services/idioma.service';

@Component({
  selector: 'app-attendant-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class AttendantDashboardComponent implements OnInit, OnDestroy {
  private readonly filaService = inject(FilaService);
  private readonly authService = inject(AuthService);
  private readonly idiomaService = inject(IdiomaService);

  pendentes = signal<Fila[]>([]);
  chamados = signal<Fila[]>([]);
  expandedId = signal<number | null>(null);
  loading = signal(true);
  totalHoje = signal(0);
  chamadosHoje = signal(0);
  atendidosHoje = signal(0);
  private intervalId: ReturnType<typeof setInterval> | null = null;

  ngOnInit(): void {
    this.loadData();
    this.intervalId = setInterval(() => this.loadData(), 5000);
  }

  ngOnDestroy(): void {
    if (this.intervalId) {
      clearInterval(this.intervalId);
    }
  }

  private loadData(): void {
    this.filaService.getByStatus('aguardando').subscribe({
      next: (data) => {
        this.pendentes.set(data);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });

    this.filaService.getByStatus('chamada').subscribe({
      next: (data) => this.chamados.set(data),
      error: () => {}
    });

    this.filaService.getAll().subscribe({
      next: (data) => {
        this.totalHoje.set(data.length);
        this.chamadosHoje.set(data.filter(f => f.status === 'chamada').length);
        this.atendidosHoje.set(data.filter(f => f.status === 'atendida').length);
      },
      error: () => {}
    });
  }

  t(key: string): string {
    return this.idiomaService.t(key);
  }

  idioma(): string {
    return this.idiomaService.currentIdioma();
  }

  toggleExpand(id: number): void {
    this.expandedId.set(this.expandedId() === id ? null : id);
  }

  isExpanded(id: number): boolean {
    return this.expandedId() === id;
  }

  private getAtendenteId(): number {
    const user = this.authService.getCurrentUser();
    return user?.idUtilizador ?? 0;
  }

  chamarSenha(item: Fila): void {
    this.filaService.chamarSenha(item.idFila, { idUtilizador: this.getAtendenteId() }).subscribe({
      next: () => this.loadData(),
      error: () => {}
    });
  }

  confirmarAtendimento(item: Fila): void {
    this.filaService.confirmarAtendimento(item.idFila).subscribe({
      next: () => this.loadData(),
      error: () => {}
    });
  }

  cancelar(item: Fila): void {
    this.filaService.cancelar(item.idFila).subscribe({
      next: () => this.loadData(),
      error: () => {}
    });
  }

  formatTime(dateStr: string): string {
    if (!dateStr) return '--:--';
    const d = new Date(dateStr);
    return d.toLocaleTimeString('pt-BR', { hour: '2-digit', minute: '2-digit' });
  }

  getWaitTime(dateStr: string): string {
    if (!dateStr) return '';
    const now = new Date();
    const created = new Date(dateStr);
    const diff = Math.floor((now.getTime() - created.getTime()) / 60000);
    if (diff < 1) return this.idioma() === 'pt' ? 'Agora' : 'Now';
    if (diff < 60) return `${diff}min`;
    const hours = Math.floor(diff / 60);
    const mins = diff % 60;
    return `${hours}h${mins}min`;
  }
}
