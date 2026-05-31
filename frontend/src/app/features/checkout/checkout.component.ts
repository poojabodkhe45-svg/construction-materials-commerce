import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiService } from '../../core/api.service';
@Component({ standalone: true, imports: [FormsModule], templateUrl: './checkout.component.html' })
export class CheckoutComponent { addressId=''; payment=0; constructor(private api: ApiService, private router: Router) {} place() { this.api.checkout(this.addressId, this.payment).subscribe(o => this.router.navigate(['/order-success', o.id])); } }
