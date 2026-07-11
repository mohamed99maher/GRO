import { Component, inject, computed, signal } from '@angular/core';
import { CommonModule, NgClass } from '@angular/common';
import { RouterOutlet, RouterLink, RouterLinkActive, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.html',
  imports: [
    CommonModule,
    NgClass,
    RouterOutlet,
    RouterLink,
    RouterLinkActive
  ],
  standalone: true
})
export class DashboardComponent {
  private readonly router = inject(Router);
  private readonly auth = inject(AuthService);

  readonly userFirstName = this.auth.firstName;
  readonly userLastName = this.auth.lastName;
  readonly userProfilePic = this.auth.profilePictureUrl;

  readonly userFullName = computed(() => {
    const fn = this.userFirstName();
    const ln = this.userLastName();
    return fn || ln ? `${fn} ${ln}`.trim() : 'Admin';
  });

  readonly showUserDropdown = signal<boolean>(false);

  toggleUserDropdown() {
    this.showUserDropdown.update(v => !v);
  }

  logout() {
    this.auth.logout();
    this.router.navigate(['/login']);
  }

  readonly userInitials = computed(() => {
    const fn = this.userFirstName() || '';
    const ln = this.userLastName() || '';
    const initials = ((fn[0] || '') + (ln[0] || '')).toUpperCase();
    return initials || 'AD';
  });

  readonly currentDate = new Date().toLocaleDateString('en-US', {
    weekday: 'long',
    year: 'numeric',
    month: 'short',
    day: 'numeric'
  });

  // Figma SVG/Image Assets used in Header & Sidebar
  readonly imgGroup1 = 'assets/94a154b2dc1e73d34dacb05e9b419adf94da7ab4.svg';
  readonly imgVector2 = 'assets/4e6860923ea60a185c90f111409ae77091eac7de.svg';
  readonly imgGroup = 'assets/585e268f210982540c936a306bff3cfa444a30b1.svg';
  readonly imgVector = 'assets/f1d9bd1b3aeb0d53f98eaec1dcb533bdd118318b.svg';
  readonly imgVector1 = 'assets/1ef6a63ba6c7d8fef9871e5e06ecabb5ef58de83.svg';
  readonly imgVector3 = 'assets/52db4017dd89859f05ad2b9c38efab3dad4f356e.svg';
  readonly imgVector4 = 'assets/04a3f7e02e896e63792a1219b1066059e98d9a65.svg';
  readonly imgVector5 = 'assets/e8fdc43123de0bdd2a0301fe5e52b0b61fa4a415.svg';
  readonly imgVector6 = 'assets/e289be36830d678f4ecf561f23cd01cc04fcf731.svg';

  selectSidebar(item: 'dashboard' | 'users' | 'instructors' | 'courses' | 'ai-sources') {
    const routePath = item === 'dashboard' ? 'home' : item;
    this.router.navigate(['/dashboard', routePath]);
  }

  onRouteActivate(component: any) {
    if (component && component.navigate && typeof component.navigate.subscribe === 'function') {
      component.navigate.subscribe((item: any) => this.selectSidebar(item));
    }
  }
}
