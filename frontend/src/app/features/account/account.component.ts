import { Component, OnInit, signal } from '@angular/core';
import { ApiService } from '../../core/api.service';
import { AuthService } from '../../core/auth.service';
import { Order } from '../../core/models';
@Component({ standalone: true, templateUrl: './account.component.html' })
export class AccountComponent implements OnInit { orders = signal<Order[]>([]); constructor(private api: ApiService, public auth: AuthService) {} ngOnInit() { this.api.myOrders().subscribe({ next:v => this.orders.set(v), error:() => this.orders.set([]) }); } }
