import { Component, OnInit, signal } from "@angular/core";
import { RouterLink } from "@angular/router";
import { ApiService } from "../../core/api.service";
import { Category, Product } from "../../core/models";
@Component({
  standalone: true,
  imports: [RouterLink],
  templateUrl: "./home.component.html",
})
export class HomeComponent implements OnInit {
  categories = signal<Category[]>([]);
  featured = signal<Product[]>([]);
  constructor(private api: ApiService) {}
  ngOnInit() {
    this.api.categories().subscribe((v) => this.categories.set(v));
    this.api
      .products({ pageSize: 8 })
      .subscribe((v) => this.featured.set(v.items));
  }
}
