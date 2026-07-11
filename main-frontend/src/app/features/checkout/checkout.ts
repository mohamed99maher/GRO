import { Component, OnInit, inject , signal } from '@angular/core';
import { ShoppingItems } from './shopping-items/shopping-items';
import { Promocode } from './promocode/promocode';
import { AccountSection } from './account-section/account-section';
import { PaymentMethod } from './payment-method/payment-method';
import { CheckoutIcons } from "./checkout-icons/checkout-icons";
import { CourseCard } from '../../shared/ui/course-card/course-card';
import { AuthService } from '../../core/services/auth.service';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { CartService } from '../../core/services/cart.service';
import { Router } from '@angular/router';
import { CourseDto } from '../../core/models/course';
import { CourseService } from '../../core/services/Course/course-service';
import { CertificateService } from '../../core/services/certificate.service';
@Component({
 selector: 'app-checkout',
  imports: [ShoppingItems, CourseCard, Promocode, AccountSection, PaymentMethod, CheckoutIcons ],
  templateUrl: './checkout.html',
  styleUrl: './checkout.css',
})
export class Checkout implements OnInit {
  protected authService = inject(AuthService);
  public cartService = inject(CartService);
  private router = inject(Router);
  private http = inject(HttpClient);
  private readonly baseUrl = environment.baseUrl;


CourseDto=signal<CourseDto[]>([]);
selectedCourseIds = signal<number[]>([]);
  subtotal: number = 0;
  discount: number = 0;
  total: number = 0;
  appliedDiscountPercentage: number = 0;
  currentStep: number = 1;
  userAccountData: any = null;
  //isLoggedIn: boolean = false; 
public authservice=inject(AuthService);


  constructor(private courseService: CourseService,
   private certService: CertificateService, 
      private rout: Router,
) {}

//in course details component
  onGenerateCertificate(courseId: number) {
    this.certService.generateCertificate(courseId).subscribe({
      next: (response) => {
        if (response.success) {
          const certCode = response.data.certificateCode;
          console.log('Certificate generated successfully:', certCode);
          this.router.navigate(['/certificate', certCode]);
        } else {
          alert(response.message);
        }
      },
      error: (err) => console.error(err)
    });
  }

  ngOnInit() {
  this.courseService.GetTrendingCourses().subscribe({ 
    next: (response) => {
      console.log('📚 Trending courses loaded:', response.data);
           if (response && response.data) {
        this.CourseDto.set(response.data.items as unknown as CourseDto[]); 
      }

        
    },
    error: (err) => {
      console.error('Failed to load trending courses', err);
    }
  });
  this.cartService.loadCart().subscribe({
    next: (response) => {
      console.log('Cart items loaded:', response.data);
      this.cartService.cartItems.set(response.data); 
    },
    error: (err) => {
      console.error('Failed to load cart items', err);
    }
  });
    this.updateCalculations();
    //this.isLoggedIn = this.authService.isLoggedIn();
  }
get isLoggedIn(): boolean {
const token = this.authservice.getAccessToken();
  return !!token && token !== 'null' && token !== 'undefined';
}
  onSelectionChange(updatedSelectedIds: number[]) {
    this.selectedCourseIds.set(updatedSelectedIds);
    this.updateCalculations();
  }

   updateCalculations() {
    const allCartItems = this.cartService.cartItems();
    if (!allCartItems || allCartItems.length === 0) {
      this.subtotal = 0;
      this.discount = 0;
      this.total = 0;
      return;
    }

    const selectedCourses = allCartItems.filter(course => 
      this.selectedCourseIds().includes(course.courseId) || this.selectedCourseIds().includes(course.courseId)
    );

    this.subtotal = selectedCourses.reduce((sum, course) => sum + course.price, 0);
    this.discount = this.subtotal * (this.appliedDiscountPercentage / 100);
    this.total = this.subtotal - this.discount;
  }
  

  onPromoApplied(discountPercent: number) {
    this.appliedDiscountPercentage = discountPercent;
    this.updateCalculations();
  }

  handlePromoAction() {
    if (this.currentStep === 1) {
      this.currentStep = 2;
    } else if (this.currentStep === 2) {
      this.executeCheckout();
    }
  }
errorMessage = signal<string | null>(null);
executeCheckout() {
  
  this.cartService.checkoutCart().subscribe({
    next: (response: any) => {
      console.log('Checkout response from backend:', response);
      if (response && response.data?.paymentUrl) {
        console.log(' Link stripe :', response.data.paymentUrl);
        window.location.href = response.data.paymentUrl;
      } else {
        alert('stripe link has not been generated❌');
      }
    },
    error: (err) => {
      console.error(' Error with processing checkout:', err);
      const msg = err.error?.message || '';
      this.errorMessage.set(msg);
    }
  });
  
}  
isInCart(courseId: number): boolean {
  return this.cartService.cartItems().some(item => item.courseId === courseId);
}
onAccountCreated(formData: any) {
    this.userAccountData = formData;
  }



}  
 