import { Component, inject, DestroyRef, signal } from '@angular/core';
import { NavbarService } from '../../core/services/navbar.service';
import { Router, RouterOutlet, NavigationEnd } from '@angular/router';
import { AssessmentTips } from './assessment-tips/assessment-tips';
import { filter } from 'rxjs';

@Component({
  selector: 'app-smart-test',
  imports: [AssessmentTips, RouterOutlet  ],
  templateUrl: './smart-test.html',
  styleUrl: './smart-test.css'
})
export class SmartTestComponent {
  private navbarService = inject(NavbarService);
  private destroyRef = inject(DestroyRef);
  private router = inject(Router);

  readonly showIntro = signal(false);
  readonly imgTeal = 'AI.png';

  constructor() {
    this.navbarService.setMode('minimal');
    this.destroyRef.onDestroy(() => this.navbarService.reset());

    this.showIntro.set(this.router.url === '/smart-test');
    this.router.events.pipe(
      filter((e) => e instanceof NavigationEnd),
    ).subscribe(() => {
      this.showIntro.set(this.router.url === '/smart-test');
    });
  }

  onGetStarted() {
    this.router.navigate(['/smart-test', 'selection']);
  }

  onMaybeLater() {
    this.router.navigate(['']);
  }
}
