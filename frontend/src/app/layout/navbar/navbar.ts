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

  private auth = inject(Auth);

  logout(): void {

    this.auth.logout();

  }

}

