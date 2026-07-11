import { Router } from '@angular/router';
import { Component, inject, input, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../../core/services/auth.service';
import { CartService } from '../../../core/services/cart.service';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-course-card',
  imports: [CommonModule],
  templateUrl: './course-card.html',
  styleUrl: './course-card.css',
})
export class CourseCard implements OnInit {
  private readonly router = inject(Router);
  readonly id = input<number>(0);
  readonly imageSrc = input<string>('');
  readonly title = input('Web development');
  readonly instructor = input('Daniel Scott');
  readonly rating = input(4.8);
  readonly originalPrice = input(300);
  readonly discountedPrice = input(250);
  readonly saved = input(false);
  readonly totalhours = input(10);
  readonly ratingCount = input<number>(0);

  public authservice = inject(AuthService);
  public cartService = inject(CartService);
  isLoggedIn: boolean = false;
  public authService = inject(AuthService);

  public toastr = inject(ToastrService);

  ngOnInit() {
    this.isLoggedIn = this.authService.isLoggedIn();
  }

  goToCourseDetails(): void {
    this.router.navigate(['/course-details', this.id()]);
  }
  get isInCart(): boolean {
    return this.cartService.cartItems().some((item) => item.courseId === this.id());
  }

  addToCart(courseId: number) {
    console.log('adding course ID:', courseId);

    const token = this.authservice.getAccessToken();
    const isGuest = !token || token === 'null' || token === 'undefined';
    const op = this.originalPrice();

    if (isGuest) {
      console.log('User is a guest, saving to local storage...');
      let localCart = JSON.parse(localStorage.getItem('cart') || '[]');
      const isExist = localCart.some((item: any) => item.courseId === courseId);

      if (!isExist) {
        const newCartItem = {
          id: courseId,
          courseId: courseId,
          title: this.title(),
          price: this.discountedPrice(),
          imageUrl: this.imageSrc(),
          instructorName: this.instructor(),
          averageRating: this.rating(),
          totalDurationInMinutes: this.totalhours() * 60,
          ratingCount: this.ratingCount(),
          originalPrice: this.originalPrice() ?? 0,
          // originalPrice: op === 0 ? this.discountedPrice() + 100 : op,
        };

        localCart.push(newCartItem);
        console.log(this.originalPrice);
        localStorage.setItem('cart', JSON.stringify(localCart));
      }

      this.cartService.cartItems.set(localCart);
      this.cartService.lastAddedCourseId = courseId;
      this.toastr.success('Course added to cart successfully!', 'Success');
      return;
    }
    console.log('User is logged in, sending request to API...');
    this.cartService.addToCart(courseId).subscribe({
      next: (response) => {
        if (response.success) {
          this.cartService.lastAddedCourseId = courseId;
          this.cartService.loadCart().subscribe({
            next: (loadRes) => {
              if (loadRes.success) {
                this.cartService.cartItems.set(loadRes.data);
                this.toastr.success('Course added to cart successfully!', 'Success');
              }
            },
          });
        }
      },
      error: (err) => {
        console.error('error while adding course to cart:', err);
      },
    });
  }
}
