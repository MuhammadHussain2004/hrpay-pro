import { Component, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { Auth } from '../../core/services/auth';

@Component({
  selector: 'app-navbar',
  imports: [DatePipe],
  templateUrl: './navbar.html',
  styleUrl: './navbar.css'
})
export class Navbar {

  today = new Date();

  auth = inject(Auth);

  getUserInitial(): string {

    return this.auth.user()?.name
      .trim()
      .split(/\s+/)
      .slice(0, 2)
      .map(word => word.charAt(0).toUpperCase())
      .join('') || 'U';

  }

  logout(): void {

    this.auth.logout();

  }
}
