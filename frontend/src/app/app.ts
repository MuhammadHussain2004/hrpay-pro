import { Component, inject } from '@angular/core';

import { RouterOutlet } from '@angular/router';

import { Sidebar } from './layout/sidebar/sidebar';

import { Navbar } from './layout/navbar/navbar';

import { Auth } from './core/services/auth';

@Component({
  selector: 'app-root',
  imports: [
    RouterOutlet,
    Sidebar,
    Navbar
  ],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

  auth = inject(Auth);

}
