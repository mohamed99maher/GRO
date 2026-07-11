import { Component, inject, DestroyRef, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { NavbarService } from '../../core/services/navbar.service';
import { AuthService } from '../../core/services/auth.service';
import { AboutComponent } from './about/about';
import { Highlights } from './highlights/highlights';
import { CategoriesScroll } from './categories-scroll/categories-scroll';
import { FAQs } from './faqs/faqs';
import { TrendingCourses } from './trending-courses/trending-courses';

@Component({
  selector: 'app-home',
  imports: [RouterLink, AboutComponent, Highlights, CategoriesScroll, FAQs, TrendingCourses],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class HomeComponent {
  private navbarService = inject(NavbarService);
  protected readonly authService = inject(AuthService);
  private destroyRef = inject(DestroyRef);

  achievements = signal([
    { count: '250+', label: 'All Courses' },
    { count: '99k+', label: 'All Students' },
    { count: '555+', label: 'Our Mentor' },
    { count: '55+', label: 'Roadmaps' },
  ]);

  constructor() {
    this.navbarService.setMode('default');
    this.destroyRef.onDestroy(() => this.navbarService.reset());
  }
}
