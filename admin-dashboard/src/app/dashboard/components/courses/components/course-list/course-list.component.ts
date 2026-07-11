import { Component, Input, Output, EventEmitter, signal, computed } from '@angular/core';
import { CommonModule, NgClass } from '@angular/common';
import { CourseItem } from '../../courses.component';

import { DropdownComponent } from '../../../../../shared/components/dropdown/dropdown.component';

@Component({
  selector: 'app-course-list',
  templateUrl: './course-list.component.html',
  imports: [CommonModule, NgClass, DropdownComponent],
  standalone: true,
  host: { class: 'w-full' }
})
export class CourseListComponent {
  @Input() coursesList: CourseItem[] = [];
  @Output() reviewCourse = new EventEmitter<CourseItem>();
  @Output() statusChanged = new EventEmitter<{ id: number, status: 'In Review' | 'RC - Changes' | 'Approve' | 'Reject' }>();

  // Assets
  readonly imgVuesaxLinearSearchNormal = 'assets/b2567c6c0dda4e518cd25e6372b73eb82c2487be.svg';
  readonly imgVuesaxLinearArrowRight1 = 'assets/91fc72068fc071b4d1ae1eeb5451f12b5851f6fe.svg';
  readonly imgVuesaxLinearArrow3 = 'assets/bd386661b4e441c711b213fbcfc4f89db18eef26.svg';

  // Courses search and filters
  readonly coursesSearch = signal('');
  readonly coursesCategoryFilter = signal<'all' | string>('all');
  readonly coursesStatusFilter = signal<'all' | 'In Review' | 'RC - Changes' | 'Approve' | 'Reject'>('all');
  readonly coursesDateSort = signal<'asc' | 'desc'>('desc'); // Date sorting direction
  readonly coursesCurrentPage = signal<number>(1);
  readonly coursesPerPage = 6;

  readonly categoryOptions = [
    { label: 'Category: All', value: 'all' },
    { label: 'Design', value: 'Design' },
    { label: 'Development', value: 'Development' },
    { label: 'Tools', value: 'Tools' }
  ];

  readonly statusOptions = [
    { label: 'Status: All', value: 'all' },
    { label: 'In Review', value: 'In Review' },
    { label: 'RC - Changes', value: 'RC - Changes' },
    { label: 'Approved', value: 'Approve' },
    { label: 'Rejected', value: 'Reject' }
  ];

  // Computed properties for Courses overview stats
  readonly coursesStats = computed(() => {
    const list = this.coursesList;
    return {
      total: list.length,
      inReview: list.filter(c => c.status === 'In Review').length,
      rcChanges: list.filter(c => c.status === 'RC - Changes').length,
      approved: list.filter(c => c.status === 'Approve').length,
      rejected: list.filter(c => c.status === 'Reject').length
    };
  });

  // Filtered & Sorted Courses List
  readonly filteredCourses = computed(() => {
    let list = [...this.coursesList];
    
    // Search
    const search = this.coursesSearch().toLowerCase().trim();
    if (search) {
      list = list.filter(c => 
        c.courseName.toLowerCase().includes(search) ||
        c.instructorName.toLowerCase().includes(search) ||
        c.instructorEmail.toLowerCase().includes(search)
      );
    }
    
    // Category Filter
    const cat = this.coursesCategoryFilter();
    if (cat !== 'all') {
      list = list.filter(c => c.category === cat);
    }
    
    // Status Filter
    const status = this.coursesStatusFilter();
    if (status !== 'all') {
      list = list.filter(c => c.status === status);
    }
    
    // Date Sort
    const sort = this.coursesDateSort();
    list.sort((a, b) => {
      const cleanDate = (dStr: string) => dStr.replace(/،/g, ',');
      const dateA = new Date(cleanDate(a.date)).getTime();
      const dateB = new Date(cleanDate(b.date)).getTime();
      return sort === 'asc' ? dateA - dateB : dateB - dateA;
    });
    
    return list;
  });

  // Paginated Courses List
  readonly paginatedCourses = computed(() => {
    const list = this.filteredCourses();
    const startIndex = (this.coursesCurrentPage() - 1) * this.coursesPerPage;
    return list.slice(startIndex, startIndex + this.coursesPerPage);
  });

  // Total pages
  readonly coursesTotalPages = computed(() => {
    const totalItems = this.filteredCourses().length;
    return Math.max(1, Math.ceil(totalItems / this.coursesPerPage));
  });

  // Array of page numbers for pagination
  readonly coursesPageNumbers = computed(() => {
    const total = this.coursesTotalPages();
    return Array.from({ length: total }, (_, i) => i + 1);
  });

  // Set page
  setCoursesPage(page: number) {
    if (page >= 1 && page <= this.coursesTotalPages()) {
      this.coursesCurrentPage.set(page);
    }
  }

  // Toggle sort direction
  toggleCoursesDateSort() {
    this.coursesDateSort.update(current => current === 'asc' ? 'desc' : 'asc');
  }

  onReviewCourse(course: CourseItem) {
    this.reviewCourse.emit(course);
  }

  updateCourseStatus(id: number, status: 'In Review' | 'RC - Changes' | 'Approve' | 'Reject') {
    this.statusChanged.emit({ id, status });
  }
}
