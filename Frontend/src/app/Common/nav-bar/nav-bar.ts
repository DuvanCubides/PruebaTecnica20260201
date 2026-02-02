import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { RouterModule } from '@angular/router';

type UserRole = 'admin' | 'student';

@Component({
  selector: 'app-nav-bar',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './nav-bar.html',
  styleUrl: './nav-bar.css',
})
export class NavBar {
  @Input() userName = '';
  @Input() role: UserRole = 'student';

  @Output() logout = new EventEmitter<void>();

  showMenu = false;

  onLogout() {
    this.logout.emit();
  }
}
