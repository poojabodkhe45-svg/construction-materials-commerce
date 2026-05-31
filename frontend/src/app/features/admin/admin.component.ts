import { Component, OnInit, signal } from '@angular/core';
import { ApiService } from '../../core/api.service';
@Component({ standalone: true, templateUrl: './admin.component.html' })
export class AdminComponent implements OnInit { metrics = signal<{label:string; value:string|number}[]>([]); constructor(private api: ApiService) {} ngOnInit(){ this.api.dashboard().subscribe({ next:d => this.metrics.set([{label:'Total orders',value:d.totalOrders},{label:'Customers',value:d.totalCustomers},{label:'Revenue',value:'INR '+d.totalRevenue},{label:'Pending',value:d.pendingOrders}]), error:() => this.metrics.set([{label:'Login as admin', value:'Required'}]) }); } }
