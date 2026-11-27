import { Component } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { HeaderComponent } from '../../components/header/header';

interface Product {
  name: string;
  category: string;
  description: string;
  price: number;
  icon: string;
}

@Component({
  selector: 'app-product',
  standalone: true,
  imports: [CurrencyPipe, HeaderComponent],
  templateUrl: './product.html',
})
export class ProductComponent {
  protected readonly products: Product[] = [
    {
      name: 'Wireless Headphones',
      category: 'Audio',
      description: 'Comfortable sound for work and travel.',
      price: 89.99,
      icon: '🎧',
    },
    {
      name: 'Smart Watch',
      category: 'Wearables',
      description: 'Keep your everyday essentials close.',
      price: 129.99,
      icon: '⌚',
    },
    {
      name: 'Everyday Backpack',
      category: 'Accessories',
      description: 'A practical carry for wherever the day goes.',
      price: 59.5,
      icon: '🎒',
    },
    {
      name: 'Instant Camera',
      category: 'Photography',
      description: 'Capture moments and make them tangible.',
      price: 74.99,
      icon: '📷',
    },
    {
      name: 'Desk Plant',
      category: 'Home',
      description: 'A little greenery for your workspace.',
      price: 18,
      icon: '🪴',
    },
    {
      name: 'Travel Mug',
      category: 'Kitchen',
      description: 'Your favorite drink, ready to take along.',
      price: 24.95,
      icon: '☕',
    },
  ];
}
