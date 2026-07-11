import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-dashboard-side-bar',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './dashboard-side-bar.html',
  styleUrl: './dashboard-side-bar.css',
})
export class DashboardSideBar {}
