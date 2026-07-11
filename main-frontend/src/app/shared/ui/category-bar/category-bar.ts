import { Component, signal, inject, effect, DestroyRef, OnInit } from '@angular/core';
import { Router, NavigationEnd } from '@angular/router';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { toSignal } from '@angular/core/rxjs-interop';
import { filter } from 'rxjs';
import { CategoryService } from '../../../core/services/Category/category-service';

interface Category {
  id: number;
  name: string;
  active: boolean;
}

@Component({
  selector: 'app-category-bar',
  imports: [],
  templateUrl: './category-bar.html',
  styleUrl: './category-bar.css',
})
export class CategoryBar implements OnInit {
  private router = inject(Router);
  private sanitizer = inject(DomSanitizer);
  private categoryService = inject(CategoryService);
  private destroyRef = inject(DestroyRef);

  categories = signal<Category[]>([]);

  searchTerm = signal('');

  searchIcon: SafeHtml;
  micIcon: SafeHtml;

  constructor() {
    this.searchIcon = this.sanitizer.bypassSecurityTrustHtml(`
      <svg xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24" stroke-width="1.8" stroke="currentColor" class="w-5 h-5 text-text-muted">
        <path stroke-linecap="round" stroke-linejoin="round" d="m21 21-5.197-5.197m0 0A7.5 7.5 0 1 0 5.196 5.196a7.5 7.5 0 0 0 10.607 10.607Z" />
      </svg>
    `);
    this.micIcon = this.sanitizer.bypassSecurityTrustHtml(`
      <svg xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24" stroke-width="1.8" stroke="currentColor" class="w-5 h-5 text-text-muted">
        <path stroke-linecap="round" stroke-linejoin="round" d="M12 18.75a6 6 0 0 0 6-6v-1.5m-6 7.5a6 6 0 0 1-6-6v-1.5m6 7.5v3.75m-3.75 0h7.5M12 15.75a3 3 0 0 1-3-3V4.5a3 3 0 1 1 6 0v8.25a3 3 0 0 1-3 3Z" />
      </svg>
    `);

    const url = toSignal(this.router.events.pipe(filter((e) => e instanceof NavigationEnd)));
    effect(() => {
      const e = url();
      if (e) {
        const tree = this.router.parseUrl(this.router.url);
        const cat = tree.queryParamMap.get('category');
        this.categories.update((list) => list.map((c) => ({ ...c, active: c.name === cat })));
      }
    });
  }

  ngOnInit() {
    this.loadCategories();
  }

  private loadCategories(): void {
    const sub = this.categoryService.GetAllCategories().subscribe({
      next: (res) => {
        if (res.success && res.data) {
          this.categories.set(
            res.data.map((cat) => ({ id: cat.id, name: cat.name, active: false })),
          );
        }
      },
    });
    this.destroyRef.onDestroy(() => sub.unsubscribe());
  }

  selectCategory(catId: number) {
    this.router.navigate(['/search'], { queryParams: { category: catId } });
  }

  onSearchInput(value: string) {
    this.searchTerm.set(value);
  }

  onSearchEnter() {
    const term = this.searchTerm().trim();
    if (term) {
      this.router.navigate(['/search'], { queryParams: { q: term } });
    }
  }
}
