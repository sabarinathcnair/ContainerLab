import { Component, EventEmitter, Output } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './sidebar.html',
})
export class SidebarComponent {
  @Output() closeSidebar = new EventEmitter<void>();

  protected readonly navigationGroups = [
    {
      label: 'WORKSPACE',
      items: [
        { label: 'Dashboard', icon: '⌂', route: '/dashboard' },
        { label: 'Product', icon: '▦', route: '/product' },
        { label: 'Category', icon: '▤', route: '/category' },
      ],
    },
  ];
}
