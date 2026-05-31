import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Cart, Category, Order, PagedResult, Product } from './models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private api = 'https://localhost:7044/api';
  private guestKey = localStorage.getItem('guestKey') ?? crypto.randomUUID();
  constructor(private http: HttpClient) { localStorage.setItem('guestKey', this.guestKey); }
  categories(): Observable<Category[]> { return this.http.get<Category[]>(this.api + '/categories'); }
  products(query: Record<string, string | number | undefined> = {}): Observable<PagedResult<Product>> { let params = new HttpParams(); Object.entries(query).forEach(([k,v]) => { if (v !== undefined && v !== '') params = params.set(k, String(v)); }); return this.http.get<PagedResult<Product>>(this.api + '/products', { params }); }
  product(slug: string): Observable<Product> { return this.http.get<Product>(this.api + '/products/' + slug); }
  cart(): Observable<Cart> { return this.http.get<Cart>(this.api + '/cart', { params: { guestKey: this.guestKey } }); }
  addToCart(productId: string, quantity = 1): Observable<Cart> { return this.http.post<Cart>(this.api + '/cart/items', { productId, quantity, guestKey: this.guestKey }); }
  checkout(addressId: string, paymentMethod: number): Observable<Order> { return this.http.post<Order>(this.api + '/orders/checkout', { addressId, paymentMethod, guestKey: this.guestKey }); }
  myOrders(): Observable<Order[]> { return this.http.get<Order[]>(this.api + '/orders'); }
  dashboard(): Observable<any> { return this.http.get(this.api + '/admin/dashboard'); }
}
