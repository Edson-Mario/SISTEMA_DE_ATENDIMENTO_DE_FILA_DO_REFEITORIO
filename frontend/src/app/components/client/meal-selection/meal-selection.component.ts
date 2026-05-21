import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { RefeicaoService, Refeicao } from '../../../services/refeicao.service';
import { FilaService } from '../../../services/fila.service';
import { IdiomaService } from '../../../services/idioma.service';

interface SelectedItem {
  refeicao: Refeicao;
  quantidade: number;
}

@Component({
  selector: 'app-meal-selection',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './meal-selection.component.html',
  styleUrl: './meal-selection.component.scss'
})
export class MealSelectionComponent implements OnInit {
  private readonly refeicaoService = inject(RefeicaoService);
  private readonly filaService = inject(FilaService);
  readonly idiomaService = inject(IdiomaService);
  private readonly router = inject(Router);

  step = signal(1);
  selectedTipo = signal('');
  refeicoes = signal<Refeicao[]>([]);
  selectedItems = signal<SelectedItem[]>([]);
  loading = signal(false);
  error = signal('');

  ngOnInit(): void {
    this.refeicaoService.getDisponiveis().subscribe({
      next: (data) => this.refeicoes.set(data),
      error: () => {}
    });
  }

  idioma(): string {
    return this.idiomaService.currentIdioma();
  }

  t(key: string): string {
    return this.idiomaService.t(key);
  }

  selectTipo(tipo: string): void {
    this.selectedTipo.set(tipo);
    this.step.set(2);
  }

  getFilteredRefeicoes(tipo: 'comida' | 'bebida'): Refeicao[] {
    const mealType = this.selectedTipo() === 'cafe' ? 'cafe_manha' : 'almoco';
    return this.refeicoes().filter(r =>
      r.descricao?.includes(mealType) && r.descricao?.includes(tipo)
    );
  }

  getComidas(): Refeicao[] {
    return this.getFilteredRefeicoes('comida');
  }

  getBebidas(): Refeicao[] {
    return this.getFilteredRefeicoes('bebida');
  }

  getQuantity(refeicaoId: number): number {
    const item = this.selectedItems().find(i => i.refeicao.idRefeicao === refeicaoId);
    return item ? item.quantidade : 0;
  }

  addItem(refeicao: Refeicao): void {
    const current = [...this.selectedItems()];
    const idx = current.findIndex(i => i.refeicao.idRefeicao === refeicao.idRefeicao);
    if (idx >= 0) {
      current[idx] = { ...current[idx], quantidade: current[idx].quantidade + 1 };
    } else {
      current.push({ refeicao, quantidade: 1 });
    }
    this.selectedItems.set(current);
  }

  removeItem(refeicaoId: number): void {
    const current = [...this.selectedItems()];
    const idx = current.findIndex(i => i.refeicao.idRefeicao === refeicaoId);
    if (idx >= 0) {
      if (current[idx].quantidade > 1) {
        current[idx] = { ...current[idx], quantidade: current[idx].quantidade - 1 };
      } else {
        current.splice(idx, 1);
      }
      this.selectedItems.set(current);
    }
  }

  getTotal(): number {
    return this.selectedItems().reduce((sum, item) => sum + (item.refeicao.preco * item.quantidade), 0);
  }

  getTotalItems(): number {
    return this.selectedItems().reduce((sum, item) => sum + item.quantidade, 0);
  }

  goToReview(): void {
    if (this.selectedItems().length === 0) {
      this.error.set(this.idioma() === 'pt'
        ? 'Selecione pelo menos um item'
        : 'Select at least one item');
      return;
    }
    this.error.set('');
    this.step.set(3);
  }

  goBack(): void {
    if (this.step() > 1) {
      this.step.set(this.step() - 1);
    }
  }

  gerarSenha(): void {
    this.loading.set(true);
    this.error.set('');

    // Use the first selected item as the main meal for the queue ticket
    const firstItem = this.selectedItems()[0];
    const descricao = this.selectedItems()
      .map(item => `${item.quantidade}x ${item.refeicao.nome}`)
      .join(', ');

    const payload = {
      idRefeicao: firstItem.refeicao.idRefeicao,
      descricaoPedido: descricao
    };

    this.filaService.create(payload).subscribe({
      next: () => {
        this.loading.set(false);
        this.router.navigate(['/cliente/fila']);
      },
      error: (err) => {
        this.loading.set(false);
        this.error.set(err.error?.message || (this.idioma() === 'pt'
          ? 'Erro ao gerar senha'
          : 'Error generating ticket'));
      }
    });
  }

  formatPrice(price: number): string {
    return price.toLocaleString('pt-BR', { minimumFractionDigits: 2 });
  }
}
