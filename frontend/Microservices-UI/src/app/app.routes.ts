import { Routes } from '@angular/router';
import { DashboardComponent } from './pages/dashboard/dashboard';
import { CategoryComponent } from './pages/category/category';
import { ProductComponent } from './pages/product/product';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
  { path: 'dashboard', component: DashboardComponent },
  { path: 'product', component: ProductComponent },
  { path: 'category', component: CategoryComponent },
  { path: '**', redirectTo: 'dashboard' },
];
