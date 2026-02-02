import { Component, inject } from '@angular/core';
import { NavBar } from '../../Common/nav-bar/nav-bar';
import { Router, RouterOutlet } from '@angular/router';
import { Auth } from '../../services/auth';

@Component({
  selector: 'app-private-layout',
  standalone: true,
  imports: [NavBar, RouterOutlet],
  template: `
    <app-nav-bar
      [userName]="user?.name"
      [role]="user?.role || 'student'"
      (logout)="logout()"
    ></app-nav-bar>

    <router-outlet></router-outlet>
  `,
})
export class PrivateLayout {
  private auth = inject(Auth);
  private router = inject(Router);

  user = this.auth.getUser();

  logout() {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}
