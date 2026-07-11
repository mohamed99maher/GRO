import { Component, input } from '@angular/core';

@Component({
  selector: 'app-loading-popup',
  standalone: true,
  templateUrl: './loading-popup.html',
  styleUrl: './loading-popup.css',
})
export class LoadingPopup {
  readonly progress = input(0);
}
