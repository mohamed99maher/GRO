import { Component, signal } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-categories-scroll',
  imports: [RouterLink],
  templateUrl: './categories-scroll.html',
  styleUrl: './categories-scroll.css',
})
export class CategoriesScroll {
  categories = signal([
    { name: 'Backend', rotation: -5 },
    { name: 'Frontend', rotation: 5 },
    { name: 'Database', rotation: -5 },
    { name: 'API Integration', rotation: 5 },
    { name: 'DevOps', rotation: -5 },
    { name: 'Quality Assurance', rotation: 5 },
    { name: 'Security', rotation: -5 },
  ]);
}
