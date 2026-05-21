import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { AuthService } from '../../../services/auth.service';
import { ThemeService } from '../../../services/theme.service';
import { IdiomaService } from '../../../services/idioma.service';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss'
})
export class HeaderComponent {
  private readonly authService = inject(AuthService);
  private readonly themeService = inject(ThemeService);
  private readonly idiomaService = inject(IdiomaService);
  private readonly router = inject(Router);

  readonly user = this.authService.user;
  readonly isLoggedIn = this.authService.isLoggedIn;
  readonly isDark = this.themeService.currentTheme;
  readonly idioma = this.idiomaService.currentIdioma;
  readonly menuOpen = signal(false);

  toggleTheme(): void {
    this.themeService.toggle();
  }

  toggleIdioma(): void {
    const next = this.idioma() === 'pt' ? 'en' : 'pt';
    this.idiomaService.setIdioma(next);
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  toggleMenu(): void {
    this.menuOpen.set(!this.menuOpen());
  }

  closeMenu(): void {
    this.menuOpen.set(false);
  }

  t(key: string): string {
    return this.idiomaService.t(key);
  }
}
