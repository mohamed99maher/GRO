import { Injectable, signal } from '@angular/core';

export type NavbarMode = 'default' | 'course' | 'minimal';

@Injectable({ providedIn: 'root' })
export class NavbarService {
  private mode = signal<NavbarMode>('default');
  private courseName = signal('');

  readonly currentMode = this.mode.asReadonly();
  readonly currentCourseName = this.courseName.asReadonly();

  setMode(mode: NavbarMode) { this.mode.set(mode); }
  setCourseName(name: string) { this.courseName.set(name); }
  reset() { this.mode.set('default'); this.courseName.set(''); }
}
