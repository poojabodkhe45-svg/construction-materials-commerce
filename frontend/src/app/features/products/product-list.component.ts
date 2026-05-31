import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { Category, Product } from '../../core/models';
@Component({ standalone: true, imports: [FormsModule, RouterLink], templateUrl: './product-list.component.html' })
export class ProductListComponent implements OnInit { products = signal<Product[]>([]); categories = signal<Category[]>([]); total = signal(0); search=''; categoryId=''; sort='popularity'; page=1; pageSize=9; constructor(private api: ApiService) {} ngOnInit() { this.api.categories().subscribe(v => this.categories.set(v)); this.load(); } load() { this.api.products({ search:this.search, categoryId:this.categoryId, sort:this.sort, page:this.page, pageSize:this.pageSize }).subscribe(v => { this.products.set(v.items); this.total.set(v.totalCount); }); } pages() { return Math.max(1, Math.ceil(this.total()/this.pageSize)); } add(id:string) { this.api.addToCart(id).subscribe(); } }
