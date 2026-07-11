import { Component, Input, Output, EventEmitter, signal, OnInit } from '@angular/core';
import { NgClass } from '@angular/common';

export interface CourseOption {
  id: number;
  title: string;
  author: string;
  rating: string;
  ratingsCount: string;
  lectures: string;
  hours: string;
  originalPrice: string;
  salePrice: string;
  views: string;
  image: string;
}

@Component({
  selector: 'app-replace-course-modal',
  templateUrl: './replace-course-modal.html',
  styleUrl: './replace-course-modal.css',
  imports: [NgClass],
  standalone: true
})
export class ReplaceCourseModal {
  @Input() alternatives: CourseOption[] = [];
  @Input() initialSelectedId: number = 1;
  @Output() cancel = new EventEmitter<void>();
  @Output() confirm = new EventEmitter<CourseOption>();

  readonly imgClose = 'http://localhost:3845/assets/1331a9e399ea56d351fc93c698267dc03cd87589.svg';
  readonly imgTeal = 'http://localhost:3845/assets/e9866a13ccd270c4aec04cc2944bd111c403e7c2.svg';
  readonly imgUnion = 'http://localhost:3845/assets/98f83f3cc9f71dfdcd655c9e4dbbe0190c0ab574.svg';
  readonly imgVideoPlay = 'http://localhost:3845/assets/9231cb308b30d299669e4bd36415d8f0fe59a6b3.svg';
  readonly imgClock = 'http://localhost:3845/assets/0b86fa9c2d46177ac51b86f7cbc5d73d090fd4e6.svg';

  readonly selectedId = signal<number>(1);

  ngOnInit() {
    this.selectedId.set(this.initialSelectedId);
  }

  selectAlternative(id: number) {
    this.selectedId.set(id);
  }

  onCancel() {
    this.cancel.emit();
  }

  onReplace() {
    const selected = this.alternatives.find(a => a.id === this.selectedId());
    if (selected) {
      this.confirm.emit(selected);
    }
  }
}
