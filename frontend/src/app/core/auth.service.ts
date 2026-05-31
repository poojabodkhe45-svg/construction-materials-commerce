import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';
import { AuthResponse } from './models';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private api = 'https://localhost:7044/api/auth';
  token = signal(localStorage.getItem('accessToken'));
  user = signal(localStorage.getItem('user') ? JSON.parse(localStorage.getItem('user')!) : null);
  constructor(private http: HttpClient) {}
  login(email:string, password:string) { return this.http.post<AuthResponse>(this.api + '/login', { email, password }).pipe(tap(r => this.store(r))); }
  register(fullName:string, email:string, password:string, phoneNumber:string) { return this.http.post<AuthResponse>(this.api + '/register', { fullName, email, password, phoneNumber }).pipe(tap(r => this.store(r))); }
  logout() { localStorage.removeItem('accessToken'); localStorage.removeItem('user'); this.token.set(null); this.user.set(null); }
  private store(r: AuthResponse) { localStorage.setItem('accessToken', r.accessToken); localStorage.setItem('user', JSON.stringify(r.user)); this.token.set(r.accessToken); this.user.set(r.user); }
}
