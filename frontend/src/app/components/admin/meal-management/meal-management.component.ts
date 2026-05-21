import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RefeicaoService, Refeicao } from '../../../services/refeicao.service';
import { IdiomaService } from '../../../services/idioma.service';

@Component({
  selector: 'app-meal-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './meal-management.component.html',
  styleUrl: './meal-management.component.scss'
})
export class MealManagementComponent implements OnInit {
  private readonly refeicaoService = inject(RefeicaoService);
  private readonly idiomaService = inject(IdiomaService);

  refeicoes = signal<Refeicao[]>([]);
  loading = signal(true);
  showAddForm = signal(false);
  editingId = signal<number | null>(null);
  deleteConfirmId = signal<number | null>(null);

  newNome = '';
  newDescricao = '';
  newPreco = 0;
  newQuantidade = 0;
  newDisponibilidade = true;

  editNome = '';
  editDescricao = '';
  editPreco = 0;
  editQuantidade = 0;
  editDisponibilidade = true;

  ngOnInit(): void {
    this.loadRefeicoes();
  }

  private loadRefeicoes(): void {
    this.refeicaoService.getAll().subscribe({
      next: (data) => {
        this.refeicoes.set(data);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  t(key: string): string {
    return this.idiomaService.t(key);
  }

  idioma(): string {
    return this.idiomaService.currentIdioma();
  }

  toggleAddForm(): void {
    this.showAddForm.set(!this.showAddForm());
    if (!this.showAddForm()) {
      this.resetNewForm();
    }
  }

  private resetNewForm(): void {
    this.newNome = '';
    this.newDescricao = '';
    this.newPreco = 0;
    this.newQuantidade = 0;
    this.newDisponibilidade = true;
  }

  addRefeicao(): void {
    if (!this.newNome || this.newPreco <= 0) return;

    this.refeicaoService.create({
      nome: this.newNome,
      descricao: this.newDescricao,
      preco: this.newPreco,
      quantidade: this.newQuantidade,
      disponibilidade: this.newDisponibilidade
    }).subscribe({
      next: () => {
        this.showAddForm.set(false);
        this.resetNewForm();
        this.loadRefeicoes();
      },
      error: () => {}
    });
  }

  startEdit(refeicao: Refeicao): void {
    this.editingId.set(refeicao.idRefeicao);
    this.editNome = refeicao.nome;
    this.editDescricao = refeicao.descricao || '';
    this.editPreco = refeicao.preco;
    this.editQuantidade = refeicao.quantidade;
    this.editDisponibilidade = refeicao.disponibilidade;
  }

  cancelEdit(): void {
    this.editingId.set(null);
  }

  saveEdit(id: number): void {
    this.refeicaoService.update(id, {
      nome: this.editNome,
      descricao: this.editDescricao,
      preco: this.editPreco,
      quantidade: this.editQuantidade,
      disponibilidade: this.editDisponibilidade
    }).subscribe({
      next: () => {
        this.editingId.set(null);
        this.loadRefeicoes();
      },
      error: () => {}
    });
  }

  toggleDisponibilidade(refeicao: Refeicao): void {
    this.refeicaoService.update(refeicao.idRefeicao, {
      disponibilidade: !refeicao.disponibilidade
    }).subscribe({
      next: () => this.loadRefeicoes(),
      error: () => {}
    });
  }

  confirmDelete(id: number): void {
    this.deleteConfirmId.set(id);
  }

  cancelDelete(): void {
    this.deleteConfirmId.set(null);
  }

  deleteRefeicao(id: number): void {
    this.refeicaoService.delete(id).subscribe({
      next: () => {
        this.deleteConfirmId.set(null);
        this.loadRefeicoes();
      },
      error: () => {}
    });
  }

  formatPrice(price: number): string {
    return price.toLocaleString('pt-BR', { minimumFractionDigits: 2 });
  }
}
