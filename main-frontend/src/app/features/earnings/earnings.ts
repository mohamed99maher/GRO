import { CommonModule } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { InstructorSidebar } from '../instructor/shared/instructor-sidebar/instructor-sidebar';
import { InstructorNavItem } from '../instructor/interfaces/instructor-nav-item';
import { InstructorApiService } from '../instructor/services/instructor-api.service';

type WithdrawalStatus = 'Completed' | 'Pending' | 'Failed';

@Component({
  selector: 'app-earnings',
  imports: [CommonModule, FormsModule, InstructorSidebar],
  templateUrl: './earnings.html',
  styleUrl: './earnings.css',
})
export class Earnings implements OnInit {
  private api = inject(InstructorApiService);

  walletData = signal<{
    fullName: string;
    totalRevenue: number;
    currentBalance: number;
    totalWithdrawals: number;
    todayRevenue: number;
  } | null>(null);

  paymentMethods = signal<
    { id: number; method: string; details: string; isDefault: boolean }[]
  >([]);

  withdrawalHistory = signal<
    { date: string; time: string; method: string; amount: number; status: string }[]
  >([]);

  selectedCardId = signal<number | null>(null);
  loading = signal(false);

  collapsed = signal(false);

  readonly navItems: InstructorNavItem[] = [
    { label: 'Dashboard', icon: 'dashboard', route: '/instructor/overview' },
    { label: 'My Courses', icon: 'courses', route: '/instructor/my-courses' },
    { label: 'My Earnings', icon: 'earnings', route: '/instructor/earnings', active: true },
    { label: 'Upload Course', icon: 'upload', route: '/instructor/dashboard' },
  ];

  withdrawalAmount: number | null = null;
  searchTerm = '';
  sortDirection: 'asc' | 'desc' = 'asc';
  showAllHistory = false;
  isAddCardOpen = false;
  requestStatus: 'idle' | 'submitted' | 'invalid' = 'idle';
  newCardMethod = '';
  newCardDetails = '';
  newCardIsDefault = false;

  get availableBalance(): number {
    return this.walletData()?.currentBalance ?? 0;
  }

  get totalRevenue(): number {
    return this.walletData()?.totalRevenue ?? 0;
  }

  get totalWithdrawals(): number {
    return this.walletData()?.totalWithdrawals ?? 0;
  }

  get todayRevenue(): number {
    return this.walletData()?.todayRevenue ?? 0;
  }

  get instructorName(): string {
    return this.walletData()?.fullName ?? 'Noha Abdelmegid';
  }

  get canRequestWithdrawal(): boolean {
    const amount = this.withdrawalAmount ?? 0;
    return amount > 0 && amount <= this.availableBalance && this.selectedCardId() !== null;
  }

  get visibleHistory() {
    const normalizedSearch = this.searchTerm.trim().toLowerCase();
    const filtered = normalizedSearch
      ? this.withdrawalHistory().filter((item) =>
          `${item.date} ${item.time} ${item.method} ${item.amount} ${item.status}`.toLowerCase().includes(normalizedSearch),
        )
      : [...this.withdrawalHistory()];

    filtered.sort((a, b) => {
      const first = new Date(`${a.date} ${a.time}`).getTime();
      const second = new Date(`${b.date} ${b.time}`).getTime();
      return this.sortDirection === 'asc' ? first - second : second - first;
    });

    return this.showAllHistory ? filtered : filtered.slice(0, 5);
  }

  ngOnInit() {
    this.loadData();
  }

  private loadData() {
    this.loading.set(true);

    this.api.getWalletBalance().subscribe({
      next: (res) => this.walletData.set(res.data),
      error: () => this.walletData.set(null),
    });

    this.api.getPaymentMethods().subscribe({
      next: (res) => this.paymentMethods.set(res.data),
      error: () => this.paymentMethods.set([]),
    });

    this.api.getWithdrawalHistory().subscribe({
      next: (res) => this.withdrawalHistory.set(res.data),
      error: () => this.withdrawalHistory.set([]),
      complete: () => this.loading.set(false),
    });
  }

  selectCard(cardId: number): void {
    this.selectedCardId.set(cardId);
    this.requestStatus = 'idle';
  }

  toggleAddCard(): void {
    this.isAddCardOpen = !this.isAddCardOpen;
  }

  toggleHistory(): void {
    this.showAllHistory = !this.showAllHistory;
  }

  toggleDateSort(): void {
    this.sortDirection = this.sortDirection === 'asc' ? 'desc' : 'asc';
  }

  requestWithdrawal(): void {
    if (!this.canRequestWithdrawal) {
      this.requestStatus = 'invalid';
      return;
    }

    this.api
      .requestWithdrawal({
        amount: this.withdrawalAmount!,
        paymentMethodId: this.selectedCardId()!,
      })
      .subscribe({
        next: () => {
          this.requestStatus = 'submitted';
          this.loadData();
        },
        error: () => {
          this.requestStatus = 'invalid';
        },
      });
  }

  addPaymentMethod(): void {
    this.api
      .addPaymentMethod({
        method: this.newCardMethod,
        details: this.newCardDetails,
        isDefault: this.newCardIsDefault,
      })
      .subscribe({
        next: () => {
          this.isAddCardOpen = false;
          this.newCardMethod = '';
          this.newCardDetails = '';
          this.newCardIsDefault = false;
          this.api.getPaymentMethods().subscribe((res) => this.paymentMethods.set(res.data));
        },
      });
  }

  deletePaymentMethod(id: number): void {
    this.api.deletePaymentMethod(id).subscribe({
      next: () => {
        this.api.getPaymentMethods().subscribe((res) => this.paymentMethods.set(res.data));
        if (this.selectedCardId() === id) {
          this.selectedCardId.set(null);
        }
      },
    });
  }

  getStatusClasses(status: string): string {
    const classes: Record<string, string> = {
      Completed: 'bg-[#f0fdf4] text-[#0bac47]',
      Pending: 'bg-[#fff8e1] text-[#ffc107]',
      Failed: 'bg-[#ffebee] text-[#f44336]',
    };
    return classes[status] || 'bg-[#f0fdf4] text-[#0bac47]';
  }

  formatCurrency(value: number): string {
    return value.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
  }

  formatCompactCurrency(value: number): string {
    if (value >= 1000) {
      return (value / 1000).toFixed(1).replace(/\.0$/, '') + 'K';
    }
    return value.toString();
  }
}
