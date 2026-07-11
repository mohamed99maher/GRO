import { Injectable } from '@angular/core';

import { environment } from '../../../environments/environment';

declare const google: any;

@Injectable({
  providedIn: 'root',
})
export class GoogleAuthService {
  private initialized = false;

  initialize(callback: (idToken: string) => void): void {
    if (typeof google === 'undefined' || !google.accounts?.id) {
      throw new Error('Google Identity Services is not loaded yet.');
    }

    google.accounts.id.initialize({
      client_id: environment.googleClientId,
      callback: (response: any) => {
        if (response?.credential) {
          callback(response.credential);
        }
      },
    });

    this.initialized = true;
  }

  signIn(onPromptClosed?: () => void): void {
    if (!this.initialized) {
      throw new Error('Google sign-in has not been initialized.');
    }

    google.accounts.id.prompt((notification: any) => {
      if (
        notification.isNotDisplayed?.() ||
        notification.isSkippedMoment?.() ||
        notification.isDismissedMoment?.()
      ) {
        onPromptClosed?.();
      }
    });
  }
}
