import { Component, OnInit } from '@angular/core';
import { ProductCard } from '../product-card/product-card';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [ProductCard],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home implements OnInit {
  title = 'Welcome to ShopEase';
  cartCount = 0;

  products = [
    { name: 'Laptop', price: 50000 },
    { name: 'Smartphone', price: 25000 },
    { name: 'Headphones', price: 2000 }
  ];

  ngOnInit(): void {
    console.log('Home component initialized');
  }

  addToCart() {
    this.cartCount++;
  }
}