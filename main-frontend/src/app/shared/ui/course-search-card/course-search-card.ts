import { Component, inject, input } from '@angular/core';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-course-search-card',
  imports: [],
  templateUrl: './course-search-card.html',
  styleUrl: './course-search-card.css',
})
export class CourseSearchCard {
  private readonly router = inject(Router);

  readonly Id = input(0);
  readonly imageSrc = input<string>('');
  readonly title = input('');
  readonly instructor = input('');
  readonly rating = input(0);
  readonly ratingCount = input(0);
  readonly duration = input(0);
  readonly level = input('');
  readonly price = input(0);
  readonly saved = input(false);


  public toastr = inject(ToastrService);

  getCourseDetails(Id: number): void {
    this.router.navigate([`/course-details/${Id}`]);
  }
}
