import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class LoadingService {
  isloading:BehaviorSubject<boolean> = new BehaviorSubject<boolean>(false);
  
  showLoader() {
    this.isloading.next(true);
  }

  hideLoader() {
    this.isloading.next(false);
  }
}
