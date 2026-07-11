import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { SearchFilters } from '../../../core/models/course';

@Component({
  selector: 'app-search-filters',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './search-filters.html',
  styleUrl: './search-filters.css',
})
export class SearchFiltersComponent {
  @Input() categories: { id: number; name: string }[] = [];
  @Input() totalResults = 0;
  @Input() queryText = '';
  @Output() filtersChange = new EventEmitter<SearchFilters>();

  filters: SearchFilters = {
    rating: '',
    language: '',
    level: '',
    videoDuration: '',
    subtitles: false,
    subtitleMode: 'auto',
    price: '',
  };

  selectedCategoryIds = new Set<number>();
  showAllCourses = true;
  activeSection = 'ratings';

  ratingOptions = [
    { value: '', label: 'All Ratings' },
    { value: '5', label: '5' },
    { value: '4', label: '4' },
    { value: '3', label: '3' },
    { value: '2', label: '2' },
    { value: '1', label: '1' },
  ];

  levelOptions = [
    { value: '', label: 'All Levels' },
    { value: 'Beginner', label: 'Beginner' },
    { value: 'Intermediate', label: 'Intermediate' },
    { value: 'Advanced', label: 'Advanced' },
  ];

  languageOptions = [
    { value: '', label: 'All Languages' },
    { value: 'English', label: 'English' },
    { value: 'Arabic', label: 'Arabic' },
    { value: 'French', label: 'French' },
    { value: 'Spanish', label: 'Spanish' },
  ];

  durationOptions = [
    { value: '', label: 'Any Duration' },
    { value: '0-60', label: '0–1 hour' },
    { value: '60-180', label: '1–3 hours' },
    { value: '180-360', label: '3–6 hours' },
    { value: '360-9999', label: '6+ hours' },
  ];

  priceOptions = [
    { value: '', label: 'All Prices' },
    { value: 'free', label: 'Free' },
    { value: 'paid', label: 'Paid' },
  ];

  toggleSection(name: string): void {
    this.activeSection = this.activeSection === name ? '' : name;
  }

  toggleCategory(id: number): void {
    this.showAllCourses = false;
    if (this.selectedCategoryIds.has(id)) {
      this.selectedCategoryIds.delete(id);
    } else {
      this.selectedCategoryIds.add(id);
    }
    this.emitFilters();
  }

  toggleShowAll(): void {
    this.showAllCourses = !this.showAllCourses;
    if (this.showAllCourses) {
      this.selectedCategoryIds.clear();
    }
    this.emitFilters();
  }

  emitFilters(): void {
    const f: SearchFilters = {
      ...this.filters,
      categoryId: this.showAllCourses
        ? undefined
        : this.selectedCategoryIds.size > 0
          ? Array.from(this.selectedCategoryIds)[0]
          : undefined,
    };
    this.filtersChange.emit(f);
  }
}
