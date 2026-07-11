import { Component, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { InstructorNavItem } from '../../interfaces/instructor-nav-item';

@Component({
  selector: 'app-instructor-sidebar',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './instructor-sidebar.html',
  styleUrl: './instructor-sidebar.css',
})
export class InstructorSidebar {
  readonly collapsed = input.required<boolean>();
  readonly items = input.required<InstructorNavItem[]>();
  readonly collapseToggle = output<void>();
}
