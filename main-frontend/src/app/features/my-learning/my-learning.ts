import { Component, inject, DestroyRef, signal } from '@angular/core';
import { NavbarService } from '../../core/services/navbar.service';
import { MyCoursesComponent } from './my-courses/my-courses';
import { SavedComponent } from './saved/saved';
import { LearningPathComponent } from './learning-path/learning-path';
import { ArchivedComponent } from './archived/archived';

export type TabId = 'my-courses' | 'saved' | 'learning-path' | 'archived';

export interface Tab {
  id: TabId;
  label: string;
}

@Component({
  selector: 'app-my-learning',
  imports: [MyCoursesComponent, SavedComponent, LearningPathComponent, ArchivedComponent],
  templateUrl: './my-learning.html',
  styleUrl: './my-learning.css',
})
export class MyLearningComponent {
  private navbarService = inject(NavbarService);
  private destroyRef = inject(DestroyRef);

  protected readonly tabs: Tab[] = [
    { id: 'my-courses', label: 'My Courses' },
    { id: 'saved', label: 'Saved' },
    { id: 'learning-path', label: 'Learning Path' },
    { id: 'archived', label: 'Archived' },
  ];

  protected selectedTab = signal<TabId>('my-courses');

  constructor() {
    this.navbarService.setMode('default');
    this.destroyRef.onDestroy(() => this.navbarService.reset());
  }

  selectTab(tab: TabId): void {
    this.selectedTab.set(tab);
  }
}
