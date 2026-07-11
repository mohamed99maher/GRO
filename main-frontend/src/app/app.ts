import { Component, OnInit, OnDestroy, inject, NgZone } from '@angular/core';
import { RouterOutlet, Router, NavigationEnd } from '@angular/router';
import { filter } from 'rxjs/operators';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit, OnDestroy {
  private router = inject(Router);
  private zone = inject(NgZone);
  private routerSub?: Subscription;

  private currentUrl = '';

  ngOnInit() {
    // Keep track of the current URL
    this.routerSub = this.router.events
      .pipe(filter((event): event is NavigationEnd => event instanceof NavigationEnd))
      .subscribe((event) => {
        this.currentUrl = event.urlAfterRedirects;
      });

    // Check initial status
    if (typeof window !== 'undefined' && !navigator.onLine) {
      this.handleOffline();
    }

    // Event listeners
    if (typeof window !== 'undefined') {
      window.addEventListener('online', this.handleOnline);
    }
  }

  ngOnDestroy() {
    this.routerSub?.unsubscribe();
    if (typeof window !== 'undefined') {
      window.removeEventListener('online', this.handleOnline);
    }
  }

  private handleOffline = () => {
    // Save last active URL if it's not the offline page itself
    if (this.currentUrl && this.currentUrl !== '/offline') {
      localStorage.setItem('last_active_url', this.currentUrl);
    }
    this.zone.run(() => {
      this.router.navigate(['/offline']);
    });
  };

  private handleOnline = () => {
    const lastActiveUrl = localStorage.getItem('last_active_url') || '/';
    this.zone.run(() => {
      this.router.navigateByUrl(lastActiveUrl);
    });
  };
}
