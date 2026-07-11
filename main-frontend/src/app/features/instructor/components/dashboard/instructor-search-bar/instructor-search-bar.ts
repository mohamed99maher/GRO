import { Component, input, output } from '@angular/core';

@Component({
  selector: 'app-instructor-search-bar',
  standalone: true,
  templateUrl: './instructor-search-bar.html',
  styleUrl: './instructor-search-bar.css',
})
export class InstructorSearchBar {
  readonly value = input('');
  readonly valueChange = output<string>();
  readonly placeholder = input('Search');
}
