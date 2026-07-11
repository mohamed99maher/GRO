import { Component, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { CategoryService } from '../../../core/services/Category.service';
import { CategoriesResponse, Category } from '../../../core/models/category';
// import { Category } from '../../instructor/models/category';
// import CategoriesResponse

@Component({
  selector: 'app-track-selection',
  imports: [],
  templateUrl: './track-selection.html',
  styleUrl: './track-selection.css',
})
export class TrackSelection {
  private router = inject(Router);

  constructor(private categoryService: CategoryService) {}

  // Figma assets
  readonly imgVuesaxLinearSearchNormal = 'assets/images/search-normal.png';
  readonly imgVuesaxLinearTickCircle = 'assets/images/tick-circle.png';

  // State
  readonly tracks = signal<Category[]>([]);
  readonly loading = signal(false);
  readonly error = signal(false);
  readonly searchTerm = signal('');
  readonly selectedTrack = signal<Category | null>(null);

  // Filtered tracks list
  readonly filteredTracks = computed(() => {
    const query = this.searchTerm().toLowerCase().trim();
    if (!query) {
      return this.tracks();
    }
    return this.tracks().filter((t) => t.name.toLowerCase().includes(query));
  });

  ngOnInit() {
    this.loading.set(true);
    this.error.set(false);
    this.categoryService.getCategories().subscribe({
      next: (res: CategoriesResponse) => {
        this.tracks.set(res.data);
        this.loading.set(false);
      },
      error: () => {
        this.error.set(true);
        this.loading.set(false);
      },
    });
  }

  onSearch(event: Event) {
    const input = event.target as HTMLInputElement;
    this.searchTerm.set(input.value);
  }

  selectTrack(track: Category) {
    this.selectedTrack.set(track);
  }

  onContinue() {
    const selected = this.selectedTrack();
    if (selected) {
      this.categoryService.submitInterests(selected.id, selected.name).subscribe({
        next: () =>
          this.router.navigate(['/smart-test', 'quiz'], { state: { categoryId: selected.id } }),
        error: () =>
          this.router.navigate(['/smart-test', 'quiz'], { state: { categoryId: selected.id } }),
      });
    }
  }
}
