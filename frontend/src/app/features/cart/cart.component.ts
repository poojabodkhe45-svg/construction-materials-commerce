import { Component, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { Cart } from '../../core/models';
@Component({ standalone: true, imports: [RouterLink], templateUrl: './cart.component.html' })
export class CartComponent implements OnInit { cart = signal<Cart | null>(null); constructor(private api: ApiService) {} ngOnInit() { this.api.cart().subscribe(v => this.cart.set(v)); } }
