import { Routes } from '@angular/router';
import { authGuard } from './core/auth.guard';

// loadComponent downloads a page's code only when it is first opened.
export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'groups' },
  {
    path: 'login',
    title: 'Log in | SplitMate',
    loadComponent: () => import('./pages/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'register',
    title: 'Create account | SplitMate',
    loadComponent: () => import('./pages/register/register.component').then(m => m.RegisterComponent)
  },
  {
    path: 'groups',
    canActivate: [authGuard],
    title: 'My groups | SplitMate',
    loadComponent: () => import('./pages/groups/groups.component').then(m => m.GroupsComponent)
  },
  {
    path: 'groups/:groupId',
    canActivate: [authGuard],
    title: 'Group | SplitMate',
    loadComponent: () => import('./pages/group/group.component').then(m => m.GroupComponent)
  },
  {
    path: 'groups/:groupId/expenses/new',
    canActivate: [authGuard],
    title: 'Add expense | SplitMate',
    loadComponent: () => import('./pages/add-expense/add-expense.component').then(m => m.AddExpenseComponent)
  },
  { path: '**', redirectTo: 'groups' }
];
