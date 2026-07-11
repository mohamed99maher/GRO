import { Component, inject, DestroyRef } from '@angular/core';
import { NavbarService } from '../../core/services/navbar.service';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-instructor',
  imports: [RouterOutlet],
  templateUrl: './instructor.html',
  styleUrl: './instructor.css',
})
export class InstructorComponent {
  private navbarService = inject(NavbarService);
  private destroyRef = inject(DestroyRef);

  constructor() {
    this.navbarService.setMode('default');
    this.destroyRef.onDestroy(() => this.navbarService.reset());
  }
}
