import { Component, Input, Output, EventEmitter, signal, HostListener, ElementRef, inject } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-dropdown',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="relative inline-block text-left font-sans">
      <!-- Trigger Button -->
      <button 
        type="button" 
        (click)="toggle()"
        class="bg-white border border-gray-200 flex gap-2 h-12 items-center justify-between px-3 py-2 relative rounded-lg shadow-sm cursor-pointer hover:bg-gray-50 text-[15px] font-semibold text-[#737d8c] min-w-[120px] outline-none">
        <span>{{ getSelectedLabel() }}</span>
        <!-- Arrow Down SVG -->
        <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="w-4 h-4 text-[#737d8c] transition-transform duration-200" [class.rotate-180]="isOpen()">
          <polyline points="6 9 12 15 18 9"></polyline>
        </svg>
      </button>

      <!-- Dropdown Menu -->
      <div 
        *ngIf="isOpen()"
        class="absolute left-0 mt-2 w-56 bg-[#f8f9fa] border border-gray-100 rounded-[8px] shadow-lg focus:outline-none z-50 p-2 flex flex-col gap-2">
        <!-- Header -->
        <div class="border-[#737d8c] border-b border-solid flex items-center pb-2 px-2">
          <span class="capitalize font-semibold text-[#071c0f] text-[18px] leading-[32px] font-sans">{{ title }}</span>
        </div>
        <!-- Options -->
        <div class="flex flex-col gap-1 pt-1">
          <button 
            *ngFor="let option of options" 
            type="button"
            (click)="selectOption(option.value)"
            class="w-full text-left capitalize font-medium text-[#737d8c] text-[16px] leading-[30px] px-2 py-1 rounded hover:bg-gray-200/50 hover:text-[#071c0f] transition-colors duration-150"
            [class.text-[#071c0f]]="value === option.value"
            [class.font-semibold]="value === option.value">
            {{ option.label }}
          </button>
        </div>
      </div>
    </div>
  `
})
export class DropdownComponent {
  @Input() title = '';
  @Input() options: { label: string; value: any }[] = [];
  @Input() value: any;
  @Output() valueChange = new EventEmitter<any>();

  readonly isOpen = signal(false);
  private readonly elementRef = inject(ElementRef);

  toggle() {
    this.isOpen.update(open => !open);
  }

  selectOption(val: any) {
    this.value = val;
    this.valueChange.emit(val);
    this.isOpen.set(false);
  }

  getSelectedLabel(): string {
    const selected = this.options.find(opt => opt.value === this.value);
    return selected ? selected.label : this.title;
  }

  @HostListener('document:click', ['$event'])
  onClickOutside(event: MouseEvent) {
    if (!this.elementRef.nativeElement.contains(event.target)) {
      this.isOpen.set(false);
    }
  }
}
