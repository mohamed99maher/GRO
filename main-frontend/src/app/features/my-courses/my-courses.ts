import { Component, inject, DestroyRef } from '@angular/core';
import { NavbarService } from '../../core/services/navbar.service';

@Component({
  selector: 'app-my-courses',
  imports: [],
  templateUrl: './my-courses.html',
  styleUrl: './my-courses.css'
})
export class MyCoursesComponent {
  private navbarService = inject(NavbarService);
  private destroyRef = inject(DestroyRef);

  constructor() {
    this.navbarService.setMode('default');
    this.destroyRef.onDestroy(() => this.navbarService.reset());
  }
}
