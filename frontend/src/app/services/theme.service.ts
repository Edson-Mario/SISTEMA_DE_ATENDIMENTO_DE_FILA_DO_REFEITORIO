import { Injectable, signal, effect } from '@angular/core';

export type Theme = 'light' | 'dark';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  private readonly theme = signal<Theme>(this.loadTheme());

  readonly currentTheme = this.theme.asReadonly();

  constructor() {
    effect(() => {
      const current = this.theme();
      document.body.classList.toggle('dark-theme', current === 'dark');
      document.body.classList.toggle('light-theme', current === 'light');
    });
  }

  private loadTheme(): Theme {
    const stored = localStorage.getItem('theme');
    if (stored === 'dark' || stored === 'light') {
      return stored;
    }
    return window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
  }

  toggle(): void {
    const next: Theme = this.theme() === 'dark' ? 'light' : 'dark';
    localStorage.setItem('theme', next);
    this.theme.set(next);
  }

  setTheme(theme: Theme): void {
    localStorage.setItem('theme', theme);
    this.theme.set(theme);
  }
}
