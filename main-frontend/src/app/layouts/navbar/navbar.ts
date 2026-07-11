import { Component, computed, HostListener, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { Location } from '@angular/common';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { NavbarService } from '../../core/services/navbar.service';

import { Router } from '@angular/router';
import { InstructorApiService } from '../../features/instructor/services/instructor-api.service';
import { AuthService } from '../../core/services/auth.service';
import { CartService } from '../../../app/core/services/cart.service';

@Component({
  selector: 'app-navbar',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './navbar.html',
  styleUrl: './navbar.css',
})
export class Navbar {
  private sanitizer = inject(DomSanitizer);
  protected readonly navbarService = inject(NavbarService);

  private location = inject(Location);
  private router = inject(Router);
  private instructorApi = inject(InstructorApiService);
  protected readonly authService = inject(AuthService);

  protected readonly initials = computed(() => {
    const user = this.authService.currentUser();
    if (!user) return 'NA';
    const f = user.firstName?.[0] || '';
    const l = user.lastName?.[0] || '';
    return (f + l).toUpperCase() || 'NA';
  });

  protected readonly showDropdown = signal(false);

  protected readonly userName = computed(() => {
    const u = this.authService.currentUser();
    if (!u) return '';
    return [u.firstName, u.lastName].filter(Boolean).join(' ') || 'User';
  });

  protected readonly userEmail = computed(() => this.authService.currentUser()?.email ?? '');

  protected readonly menuItems = [
    { label: 'Edit Profile', path: '/profile' },
    { label: 'Plans', path: '/profile/plans' },
    { label: 'Notifications', path: '/profile/notifications' },
    { label: 'Payment', path: '/profile/payment' },
  ];

  protected toggleDropdown() {
    this.showDropdown.update(v => !v);
  }

  protected closeDropdown() {
    this.showDropdown.set(false);
  }

  protected navigateTo(path: string) {
    this.showDropdown.set(false);
    this.router.navigate([path]);
  }

  protected logout() {
    this.authService.logout().subscribe({
      next: () => this.router.navigate(['/']),
      error: () => this.router.navigate(['/']),
    });
  }

  @HostListener('document:keydown.escape')
  protected onEscape() {
    this.showDropdown.set(false);
  }
  public cartService = inject(CartService);
  
  protected logo: SafeHtml;
  protected readonly navLinks = signal([
    { label: 'Home', path: '/' },
    { label: 'My Learning', path: '/my-learning' },
    { label: 'AI Assistant', path: '/ai-assistant' },
    { label: 'Road Maps', path: '/road-maps' },
    // { label: 'Instructor', path: '/instructor' },
  ]);

  constructor() {
    this.logo = this.sanitizer
      .bypassSecurityTrustHtml(`<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 134 56" fill="none" class="h-10 w-auto">
  <path d="M61.3684 2.67196C64.0172 0.568934 69.6972 1.408 72.5247 1.98999C72.5891 4.59288 72.6534 7.1922 72.7177 9.7951C76.9179 4.02874 84.3173 0.761741 91.4129 1.5294C91.9777 1.5901 92.5997 1.70792 92.9393 2.16495C93.2253 2.54699 93.2324 3.06828 93.2217 3.54673C93.1681 6.87086 93.1144 10.195 93.0573 13.5227C89.8759 13.3406 86.6516 13.1656 83.5345 13.8119C80.4174 14.4617 77.3612 16.0435 75.6203 18.7071C73.7794 21.5206 73.6364 25.0768 73.5542 28.4367C73.3397 37.038 73.1253 45.6393 72.9108 54.2406C68.825 54.4263 64.7321 54.4299 60.6463 54.2406C60.3389 54.2264 60.4247 23.0595 60.414 20.2102C60.3997 16.4398 60.5176 3.62171 60.5176 3.62171C60.5176 3.62171 61.0324 2.93617 61.372 2.66839L61.3684 2.67196Z" fill="#98D631"/>
  <path d="M98.2905 14.2046C98.1868 10.1985 98.0867 6.19243 97.9831 2.18633C97.9723 1.78644 97.9759 1.35083 98.2369 1.04734C98.4621 0.783126 98.8231 0.693863 99.1591 0.618882C108.807 -1.45201 119.449 1.76501 126.244 8.90958C133.039 16.0541 135.706 26.9013 132.893 36.3488C130.076 45.7964 121.844 53.4444 112.185 55.4617C102.526 57.479 91.8598 53.7157 85.6936 46.0249C81.4184 40.6906 79.4344 33.8709 79.1521 27.1155C79.0591 24.9018 78.3049 19.5568 80.7964 18.7713C81.8795 18.4285 93.0072 18.3571 93.0037 18.3892C92.3888 22.174 91.8383 26.0158 92.2244 29.8327C92.6104 33.646 94.026 37.4843 96.8142 40.1157C100.303 43.4077 105.661 44.3789 110.258 42.9971C115.806 41.3297 120.199 36.3238 121.132 30.6146C122.065 24.9054 119.491 18.7641 114.762 15.4222C110.033 12.0802 103.381 11.6981 98.3012 14.4796C98.3012 14.3903 98.2976 14.301 98.2941 14.2153L98.2905 14.2046Z" fill="url(#paint0_linear_1325_7539)"/>
  <path d="M43.035 16.8731C45.7865 14.0939 48.5349 11.3147 51.2864 8.53855C45.3634 4.38056 38.6004 1.23738 31.4206 0.29042C24.4075 -0.631866 15.6712 0.531016 10.1898 5.39229C4.84115 10.1364 1.30525 17.0211 0.298529 24.0663C-0.0874858 26.7591 -0.106014 29.5074 0.283088 32.2034C1.73141 42.2498 8.96687 51.3585 18.5802 54.6559C28.1935 57.9533 39.7338 55.0569 46.3393 47.3424C46.7345 50.137 47.1329 52.9316 47.5282 55.7293C50.3754 56.3401 53.2443 54.2302 54.4888 51.6022C55.7333 48.9711 55.7426 45.9482 55.7302 43.0394C55.6993 37.1016 55.6715 31.1669 55.6407 25.2291C49.9184 25.1829 44.1961 25.1366 38.4738 25.0934C37.2478 25.0842 35.9663 25.0873 34.8854 25.661C34.0547 26.1021 33.4248 26.8424 32.8751 27.6043C31.4298 29.6092 30.3922 31.9072 29.8394 34.3163C34.0702 34.4921 38.304 34.671 42.5347 34.8468C41.7133 39.7359 37.7574 43.8599 32.9893 45.2326C28.2213 46.6083 22.8603 45.3374 18.9724 42.256C15.0844 39.1776 12.6633 34.4273 12.0612 29.5074C11.6072 25.7905 12.1631 21.9194 13.8955 18.5973C16.576 13.4492 22.1222 9.92969 27.9248 9.63357C33.7274 9.34054 39.5794 12.2555 42.8775 17.0335C42.93 16.9779 42.9856 16.9255 43.0381 16.87L43.035 16.8731Z" fill="#FCFEF9"/>
  <defs>
    <linearGradient id="paint0_linear_1325_7539" x1="78.9731" y1="0" x2="134.965" y2="55.0182" gradientUnits="userSpaceOnUse">
      <stop stop-color="#22C55E"/>
      <stop offset="1" stop-color="#A3E635"/>
    </linearGradient>
  </defs>
</svg>`);
  }

  protected goBack() {
    this.location.back();
  }

  goToInstructor() {
    if (!this.authService.isLoggedIn()) {
      this.router.navigate(['/instructor/start']);
      return;
    }
    this.instructorApi.getApplicationStatus().subscribe({
      next: (response) => {
        switch (response.data) {
          case 'NotApplied':
            this.router.navigate(['/instructor/start']);
            break;

          case 'Pending':
            this.router.navigate(['/instructor/manual-review']);
            break;

          case 'Accepted':
            this.router.navigate(['/instructor/approved']);
            break;

          case 'Rejected':
            this.router.navigate(['/instructor/rejected']);
            break;

          case 'NotEligible':
            this.router.navigate(['/instructor/not-eligible']);
            break;
        }
      },

      error: () => {
        this.router.navigate(['/instructor/start']);
      },
    });
  }
}
