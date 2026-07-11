import { Component, signal, inject, computed } from '@angular/core';
import { RouterOutlet, Router, NavigationEnd } from '@angular/router';
import { Navbar } from '../navbar/navbar';
import { Footer } from '../footer/footer';
import { CategoryBar } from '../../shared/ui/category-bar/category-bar';
import { filter } from 'rxjs';

@Component({
  selector: 'app-main-layout',
  imports: [RouterOutlet, Navbar, Footer, CategoryBar],
  templateUrl: './main-layout.html',
  styleUrl: './main-layout.css',
})
export class MainLayout {
  private router = inject(Router);

  protected currentUrl = signal('');

  protected showCategoryBar = computed(() => {
    const url = this.currentUrl();
    return url === '/' || url.startsWith('/search');
    // return (
    //   !url.startsWith('/road-maps') &&
    //   !url.startsWith('/smart-test') &&
    //   !url.startsWith('/instructor')
    // );
  });

  protected contentPadding = computed(() => (this.showCategoryBar() ? 'pt-40' : 'pt-24'));

  constructor() {
    this.router.events.pipe(filter((e) => e instanceof NavigationEnd)).subscribe(() => {
      this.currentUrl.set(this.router.url);
    });
  }
}
