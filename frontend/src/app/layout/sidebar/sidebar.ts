import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-sidebar',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.css'
})
export class Sidebar {

  menuItems = [
    { name: 'Dashboard', icon: '▦', route: '/dashboard' },
    { name: 'Employees', icon: '♙', route: '/employees' },
    { name: 'Attendance', icon: '◷', route: '/attendance' },
    { name: 'Payroll', icon: '▤', route: '/payroll' }
  ];

}
