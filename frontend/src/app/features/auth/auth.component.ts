import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth.service';
@Component({ standalone: true, imports: [FormsModule], templateUrl: './auth.component.html' })
export class AuthComponent { email='admin@buildmart.local'; password='Admin@12345'; fullName=''; phone=''; regEmail=''; regPassword=''; constructor(private auth: AuthService, private router: Router) {} login(){ this.auth.login(this.email,this.password).subscribe(() => this.router.navigate(['/account'])); } register(){ this.auth.register(this.fullName,this.regEmail,this.regPassword,this.phone).subscribe(() => this.router.navigate(['/account'])); } }
