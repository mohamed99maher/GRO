import { Component, inject, OnInit, signal } from '@angular/core';
import { CourseCard } from '../../../shared/ui/course-card/course-card';
import { WishlistService } from '../../../core/services/Wishlist/wishlist-service';
import { WishlistItem } from '../../../core/models/wishlist';

@Component({
  selector: 'app-saved',
  imports: [CourseCard],
  templateUrl: './saved.html',
  styleUrl: './saved.css',
})
export class SavedComponent implements OnInit {
  private wishlistService = inject(WishlistService);
  courses = signal<WishlistItem[]>([]);
  loading = signal(true);

  ngOnInit(): void {
    this.wishlistService.getAll().subscribe({
      next: (res) => {
        this.courses.set(res.data);
        this.loading.set(false);
      },
      error: () => this.loading.set(false),
    });
  }
}
