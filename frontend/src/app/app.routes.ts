import { Routes } from '@angular/router';
import { authGuard } from './guards/auth.guard';
import { roleGuard } from './guards/role.guard';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./components/home/home.component').then(m => m.HomeComponent)
  },
  {
    path: 'login',
    loadComponent: () =>
      import('./components/auth/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'register',
    loadComponent: () =>
      import('./components/auth/register/register.component').then(m => m.RegisterComponent)
  },
  {
    path: 'recuperar-senha',
    loadComponent: () =>
      import('./components/auth/recover-password/recover-password.component').then(m => m.RecoverPasswordComponent)
  },
  {
    path: 'cliente/selecionar',
    loadComponent: () =>
      import('./components/client/meal-selection/meal-selection.component').then(m => m.MealSelectionComponent),
    canActivate: [authGuard]
  },
  {
    path: 'cliente/fila',
    loadComponent: () =>
      import('./components/client/queue-status/queue-status.component').then(m => m.QueueStatusComponent),
    canActivate: [authGuard]
  },
  {
    path: 'atendente',
    loadComponent: () =>
      import('./components/attendant/dashboard/dashboard.component').then(m => m.AttendantDashboardComponent),
    canActivate: [roleGuard],
    data: { role: 'Atendente' }
  },
  {
    path: 'admin',
    loadComponent: () =>
      import('./components/admin/dashboard/dashboard.component').then(m => m.AdminDashboardComponent),
    canActivate: [roleGuard],
    data: { role: 'Administrador' }
  },
  {
    path: 'admin/utilizadores',
    loadComponent: () =>
      import('./components/admin/user-management/user-management.component').then(m => m.UserManagementComponent),
    canActivate: [roleGuard],
    data: { role: 'Administrador' }
  },
  {
    path: 'admin/refeicoes',
    loadComponent: () =>
      import('./components/admin/meal-management/meal-management.component').then(m => m.MealManagementComponent),
    canActivate: [roleGuard],
    data: { role: 'Administrador' }
  },
  {
    path: 'admin/atendentes',
    loadComponent: () =>
      import('./components/admin/attendant-management/attendant-management.component').then(m => m.AttendantManagementComponent),
    canActivate: [roleGuard],
    data: { role: 'Administrador' }
  },
  {
    path: 'admin/relatorios',
    loadComponent: () =>
      import('./components/admin/reports/reports.component').then(m => m.ReportsComponent),
    canActivate: [roleGuard],
    data: { role: 'Administrador' }
  },
  {
    path: '**',
    redirectTo: ''
  }
];
