import { Component, OnInit, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/api.service';
import { Product } from '../../core/models';
@Component({ standalone: true, imports: [FormsModule, RouterLink], templateUrl: './product-detail.component.html' })
export class ProductDetailComponent implements OnInit { product = signal<Product | null>(null); qty=1; constructor(private route: ActivatedRoute, private api: ApiService) {} ngOnInit() { this.api.product(this.route.snapshot.paramMap.get('slug')!).subscribe(v => this.product.set(v)); } add(id:string) { this.api.addToCart(id, this.qty).subscribe(); } }
