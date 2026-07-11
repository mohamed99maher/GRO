import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-offline',
  imports: [],
  templateUrl: './offline.html',
  styleUrl: './offline.css',
})
export class OfflineComponent {
  private router = inject(Router);

  tryAgain() {
    if (typeof window !== 'undefined' && navigator.onLine) {
      const lastActiveUrl = localStorage.getItem('last_active_url') || '/';
      this.router.navigateByUrl(lastActiveUrl);
    } else {
      // Still offline, reload to trigger native status checks or just let it stay
      window.location.reload();
    }
  }
}
