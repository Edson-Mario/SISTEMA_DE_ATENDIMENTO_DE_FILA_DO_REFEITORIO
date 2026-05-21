import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { AuthService } from '../../../services/auth.service';
import { IdiomaService } from '../../../services/idioma.service';

@Component({
  selector: 'app-recover-password',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './recover-password.component.html',
  styleUrl: './recover-password.component.scss'
})
export class RecoverPasswordComponent {
  private readonly authService = inject(AuthService);
  private readonly idiomaService = inject(IdiomaService);
  private readonly router = inject(Router);

  step = signal(1);
  email = '';
  novaSenha = '';
  confirmarSenha = '';
  loading = signal(false);
  error = signal('');

  t(key: string): string {
    return this.idiomaService.t(key);
  }

  idioma(): string {
    return this.idiomaService.currentIdioma();
  }

  verificarEmail(): void {
    if (!this.email) {
      this.error.set(this.idioma() === 'pt'
        ? 'Informe seu email'
        : 'Enter your email');
      return;
    }

    this.loading.set(true);
    this.error.set('');

    this.authService.recuperarSenha(this.email).subscribe({
      next: () => {
        this.loading.set(false);
        this.step.set(2);
      },
      error: (err) => {
        this.loading.set(false);
        this.error.set(err.error?.message || (this.idioma() === 'pt'
          ? 'Email nao encontrado no sistema'
          : 'Email not found in the system'));
      }
    });
  }

  redefinirSenha(): void {
    this.error.set('');

    if (!this.novaSenha || !this.confirmarSenha) {
      this.error.set(this.idioma() === 'pt'
        ? 'Preencha todos os campos'
        : 'Fill in all fields');
      return;
    }

    if (this.novaSenha.length < 6) {
      this.error.set(this.idioma() === 'pt'
        ? 'A senha deve ter pelo menos 6 caracteres'
        : 'Password must have at least 6 characters');
      return;
    }

    if (this.novaSenha !== this.confirmarSenha) {
      this.error.set(this.idioma() === 'pt'
        ? 'As senhas nao coincidem'
        : 'Passwords do not match');
      return;
    }

    this.loading.set(true);

    this.authService.redefinirSenha(this.email, this.novaSenha).subscribe({
      next: () => {
        this.loading.set(false);
        this.router.navigate(['/login']);
      },
      error: (err) => {
        this.loading.set(false);
        this.error.set(err.error?.message || (this.idioma() === 'pt'
          ? 'Erro ao redefinir senha'
          : 'Error resetting password'));
      }
    });
  }

  voltar(): void {
    if (this.step() === 2) {
      this.step.set(1);
      this.novaSenha = '';
      this.confirmarSenha = '';
      this.error.set('');
    } else {
      this.router.navigate(['/login']);
    }
  }
}
