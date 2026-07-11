import { Component, input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-spinner',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div *ngIf="visible()" class="flex flex-col items-center justify-center w-full gap-4" [style.minHeight]="minHeight()">
      <div class="spinner-ring">
        <div></div><div></div><div></div><div></div>
      </div>
      <p *ngIf="message()" class="text-[#737d8c] text-sm font-medium">{{ message() }}</p>
    </div>
  `,
  styles: [`
    .spinner-ring {
      display: inline-block;
      position: relative;
      width: 52px;
      height: 52px;
    }
    .spinner-ring div {
      box-sizing: border-box;
      display: block;
      position: absolute;
      width: 44px;
      height: 44px;
      margin: 4px;
      border: 4px solid transparent;
      border-radius: 50%;
      animation: spinner-ring 1.2s cubic-bezier(0.5, 0, 0.5, 1) infinite;
      border-top-color: #0bac47;
    }
    .spinner-ring div:nth-child(1) { animation-delay: -0.45s; }
    .spinner-ring div:nth-child(2) { animation-delay: -0.3s; }
    .spinner-ring div:nth-child(3) { animation-delay: -0.15s; }
    @keyframes spinner-ring {
      0%   { transform: rotate(0deg); }
      100% { transform: rotate(360deg); }
    }
  `]
})
export class SpinnerComponent {
  readonly visible = input<boolean>(true);
  readonly message = input<string>('Loading...');
  readonly minHeight = input<string>('320px');
}
