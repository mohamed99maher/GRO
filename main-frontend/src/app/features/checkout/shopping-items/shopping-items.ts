import { Component , Input , Output , EventEmitter, inject, OnInit, signal } from '@angular/core';
import { CheckoutIcons } from '../checkout-icons/checkout-icons';
import { CartService } from '../../../core/services/cart.service';
import { LoadingService } from '../../../core/services/loading.service';
import { ActivatedRoute } from '@angular/router';
import { CartItemResponseDto } from '../../../core/models/cart';
import { CourseDto } from '../../../core/models/course';
import { AuthService } from '../../../core/services/auth.service';
import { ToastrService } from 'ngx-toastr';
import { input } from '@angular/core';
@Component({
  selector: 'app-shopping-items',
  imports: [CheckoutIcons ],
  templateUrl: './shopping-items.html',
  styleUrl: './shopping-items.css',
})
export class ShoppingItems implements OnInit 
{
  public toastr = inject(ToastrService);
  private route = inject(ActivatedRoute);
  public loadingService = inject(LoadingService);
  public cartService = inject(CartService);
  cartItems = input<CartItemResponseDto[]>([]);
@Input() courseDto:CourseDto[] = [];
  @Input() selectedIds: number[] = []; 
  @Output() selectionChanged = new EventEmitter<number[]>();
  showloader=signal<boolean> (false);
  isloggedin: boolean = false;


  //for confirm delete 
  showDeleteModal = signal<boolean>(false);
  courseIdToDelete: number | null = null;

  constructor(private authservice: AuthService) {}
ngOnInit() {
this.isLoadingState();
  
const token = this.authservice.getAccessToken();
const isGuest = !token || token === 'null' || token === 'undefined';
  
  if (!isGuest) {
    this.cartService.loadCart().subscribe({
      next: (res) => {
        if (res.success) {
            const allIds = this.cartService.cartItems().map(item => item.courseId);
          this.selectedIds = allIds;
          this.selectionChanged.emit(this.selectedIds);
          
          this.cartService.lastAddedCourseId = null;
          
        }
      }
    });
  } else {
    console.log('Page loaded as Guest, rendering cart from localStorage...');
        const localCart = JSON.parse(localStorage.getItem('cart') || '[]');
        this.cartService.cartItems.set(localCart);
    const autoSelectId = this.cartService.lastAddedCourseId;
 const allIds = localCart.map((item: any) => item.courseId);
    this.selectedIds = allIds;
    this.selectionChanged.emit(this.selectedIds);
    
    this.cartService.lastAddedCourseId = null;
  
}}
isLoadingState() {
  this.loadingService.isloading.subscribe((value) => {
    this.showloader.set(value);
  });
}

toggleSelection(courseId: number) {
  const currentSelected = [...this.selectedIds];
  const index = currentSelected.indexOf(courseId);
  if (index > -1) {
    this.openDeleteConfirmation(courseId);
  } else {
    currentSelected.push(courseId); 
    this.selectedIds = currentSelected;
    this.selectionChanged.emit(currentSelected);
  }
}
openDeleteConfirmation(courseId: number) {
    this.courseIdToDelete = courseId;
    this.showDeleteModal.set(true); 
  }

  cancelDelete() {
    this.showDeleteModal.set(false);
    this.courseIdToDelete = null;
  }
  confirmDelete() {
    if (this.courseIdToDelete !== null) {
      this.removeFromCart(this.courseIdToDelete);
      this.showDeleteModal.set(false);
      this.courseIdToDelete = null;
    }
  }
removeFromCart(courseId: number) {
    const token = this.authservice.getAccessToken();
    const isGuest = !token || token === 'null' || token === 'undefined';
    if (isGuest) {
      console.log('Removing item as Guest...');
      let localCart = JSON.parse(localStorage.getItem('cart') || '[]');
      localCart = localCart.filter((item: any) => item.courseId !== courseId);
      localStorage.setItem('cart', JSON.stringify(localCart));
            this.cartService.cartItems.update(items => 
        items.filter(item => item.courseId !== courseId)
      );

      if (this.selectedIds.includes(courseId)) {
        const updatedSelected = this.selectedIds.filter(id => id !== courseId);
        this.selectedIds = updatedSelected;
        this.selectionChanged.emit(updatedSelected); 
      }
      this.toastr.error('Course removed from cart', 'Deleted'); 
      return; 
    }
  // User handling
  this.cartService.deleteFromCart(courseId).subscribe({
    next: (res) => {
      if (res.success) {
        this.cartService.cartItems.update(items => 
          items.filter(item => item.courseId !== courseId)
        );
        if (this.selectedIds.includes(courseId)) {
          const updatedSelected = this.selectedIds.filter(id => id !== courseId);
          this.selectedIds = updatedSelected; 
          this.selectionChanged.emit(updatedSelected); 
          console.log('removing user')
        }
        this.toastr.error('Course removed from cart', 'Deleted'); 
      }
    },
    error: (err) => {
      console.error('error while removing course from cart:', err);
    }
  });
}
isMenuOpen  = signal<number | null>(null);

toggleMenu(courseId: number): void {
  this.isMenuOpen .update(currentId => currentId === courseId ? null : courseId);
}

closeMenu(): void {
  this.isMenuOpen .set(null); 
}

convertToHours(minutes: number): number {
  return Math.floor(minutes / 60);
}

}
