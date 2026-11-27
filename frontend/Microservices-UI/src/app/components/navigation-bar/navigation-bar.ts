import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-navigation-bar',
  standalone: true,
  templateUrl: './navigation-bar.html',
})
export class NavigationBarComponent {
  @Input() menuExpanded = false;
  @Output() menuToggle = new EventEmitter<void>();
}
