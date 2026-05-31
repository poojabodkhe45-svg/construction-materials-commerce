import 'zone.js';
import { bootstrapApplication } from '@angular/platform-browser';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideRouter, Routes } from '@angular/router';
import { AppComponent } from './app/app.component';
import { authInterceptor } from './app/core/auth.interceptor';
const routes: Routes = [
  { path: '', loadComponent: () => import('./app/features/home/home.component').then(m => m.HomeComponent) },
  { path: 'products', loadComponent: () => import('./app/features/products/product-list.component').then(m => m.ProductListComponent) },
  { path: 'products/:slug', loadComponent: () => import('./app/features/products/product-detail.component').then(m => m.ProductDetailComponent) },
  { path: 'cart', loadComponent: () => import('./app/features/cart/cart.component').then(m => m.CartComponent) },
  { path: 'checkout', loadComponent: () => import('./app/features/checkout/checkout.component').then(m => m.CheckoutComponent) },
  { path: 'order-success/:id', loadComponent: () => import('./app/features/order-success/order-success.component').then(m => m.OrderSuccessComponent) },
  { path: 'auth', loadComponent: () => import('./app/features/auth/auth.component').then(m => m.AuthComponent) },
  { path: 'account', loadComponent: () => import('./app/features/account/account.component').then(m => m.AccountComponent) },
  { path: 'admin', loadComponent: () => import('./app/features/admin/admin.component').then(m => m.AdminComponent) },
  { path: '**', redirectTo: '' }
];
bootstrapApplication(AppComponent, { providers: [provideRouter(routes), provideHttpClient(withInterceptors([authInterceptor]))] }).catch(err => console.error(err));
