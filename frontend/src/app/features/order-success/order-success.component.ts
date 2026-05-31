import { Component } from '@angular/core';
import { RouterLink, ActivatedRoute } from '@angular/router';
@Component({ standalone: true, imports: [RouterLink], templateUrl: './order-success.component.html' })
export class OrderSuccessComponent { id: string | null; constructor(route: ActivatedRoute) { this.id = route.snapshot.paramMap.get('id'); } }
