import { Component, inject, signal, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FilaService, Fila } from '../../services/fila.service';
import { IdiomaService } from '../../services/idioma.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss'
})
export class HomeComponent implements OnInit, OnDestroy {
  private readonly filaService = inject(FilaService);
  private readonly idiomaService = inject(IdiomaService);

  aguardando = signal<Fila[]>([]);
  chamados = signal<Fila[]>([]);
  loading = signal(true);
  private intervalId: ReturnType<typeof setInterval> | null = null;

  ngOnInit(): void {
    this.loadData();
    this.intervalId = setInterval(() => this.loadData(), 10000);
  }

  ngOnDestroy(): void {
    if (this.intervalId) {
      clearInterval(this.intervalId);
    }
  }

  private loadData(): void {
    this.filaService.getByStatus('aguardando').subscribe({
      next: (data) => {
        this.aguardando.set(data);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });

    this.filaService.getByStatus('chamada').subscribe({
      next: (data) => this.chamados.set(data),
      error: () => {}
    });
  }

  t(key: string): string {
    return this.idiomaService.t(key);
  }

  idioma(): string {
    return this.idiomaService.currentIdioma();
  }

  formatTime(dateStr: string): string {
    if (!dateStr) return '';
    const d = new Date(dateStr);
    return d.toLocaleTimeString('pt-BR', { hour: '2-digit', minute: '2-digit' });
  }
}
