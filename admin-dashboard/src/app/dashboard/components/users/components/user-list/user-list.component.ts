import { Component, signal, computed, Output, EventEmitter, inject, OnInit } from '@angular/core';
import { CommonModule, NgClass } from '@angular/common';

export interface UserItem {
  id: number;
  name: string;
  firstName: string;
  lastName: string;
  email: string;
  role: 'Instructor' | 'Student';
  coursesCount: number;
  joinDate: string;
  lastSeen: string;
  lastSeenSubtitle?: string;
  isActive: boolean;
  avatarUrl: string;
}

import { DropdownComponent } from '../../../../../shared/components/dropdown/dropdown.component';
import { SpinnerComponent } from '../../../../../shared/components/spinner/spinner.component';
import { AdminApiService } from '../../../../../services/admin-api.service';

@Component({
  selector: 'app-user-list',
  templateUrl: './user-list.component.html',
  imports: [CommonModule, NgClass, DropdownComponent, SpinnerComponent],
  standalone: true,
  host: { class: 'w-full' }
})
export class UserListComponent implements OnInit {
  private readonly api = inject(AdminApiService);

  @Output() viewUser = new EventEmitter<UserItem>();

  // Assets
  readonly imgUserAvatar = 'assets/9e8b842c14a04d7027e96eaba8efc9cb52d09d67.png';
  readonly imgVuesaxLinearSearchNormal = 'assets/b2567c6c0dda4e518cd25e6372b73eb82c2487be.svg';
  readonly imgVuesaxLinearArrowRight1 = 'assets/91fc72068fc071b4d1ae1eeb5451f12b5851f6fe.svg';
  readonly imgVuesaxLinearArrow3 = 'assets/bd386661b4e441c711b213fbcfc4f89db18eef26.svg';

  // State
  readonly selectedUserIds = signal<number[]>([]);
  readonly searchFilter = signal('');
  readonly statusFilter = signal<'all' | 'active' | 'inactive'>('all');
  readonly roleFilter = signal<'all' | 'Instructor' | 'Student'>('all');
  readonly isBulkEmailModalOpen = signal<boolean>(false);
  readonly loading = signal(true);

  readonly statusOptions = [
    { label: 'All Status', value: 'all' },
    { label: 'Active', value: 'active' },
    { label: 'Inactive', value: 'inactive' }
  ];

  readonly roleOptions = [
    { label: 'All Roles', value: 'all' },
    { label: 'Instructor', value: 'Instructor' },
    { label: 'Student', value: 'Student' }
  ];

  readonly usersList = signal<UserItem[]>([]);

  ngOnInit() {
    this.loadUsers();
  }

  private loadUsers() {
    this.loading.set(true);
    this.api.getUsers({ pageSize: 100 }).subscribe({
      next: res => { this.usersList.set(res.items); this.loading.set(false); },
      error: () => this.loading.set(false)
    });
  }

  // Filtered Users List
  readonly filteredUsers = computed(() => {
    return this.usersList().filter(user => {
      const matchesSearch = user.name.toLowerCase().includes(this.searchFilter().toLowerCase()) ||
                            user.email.toLowerCase().includes(this.searchFilter().toLowerCase());
      
      const matchesStatus = this.statusFilter() === 'all' ||
                            (this.statusFilter() === 'active' && user.isActive) ||
                            (this.statusFilter() === 'inactive' && !user.isActive);

      const matchesRole = this.roleFilter() === 'all' || user.role === this.roleFilter();

      return matchesSearch && matchesStatus && matchesRole;
    });
  });

  // Checkbox helpers
  readonly isAllSelected = computed(() => {
    const list = this.filteredUsers();
    if (list.length === 0) return false;
    return list.every(u => this.selectedUserIds().includes(u.id));
  });

  readonly selectedUsers = computed(() => {
    return this.usersList().filter(user => this.selectedUserIds().includes(user.id));
  });

  toggleSelectAll() {
    const list = this.filteredUsers();
    if (this.isAllSelected()) {
      const listIds = list.map(u => u.id);
      this.selectedUserIds.update(current => current.filter(id => !listIds.includes(id)));
    } else {
      const listIds = list.map(u => u.id);
      this.selectedUserIds.update(current => Array.from(new Set([...current, ...listIds])));
    }
  }

  isUserSelected(id: number): boolean {
    return this.selectedUserIds().includes(id);
  }

  toggleSelectUser(id: number) {
    this.selectedUserIds.update(current => {
      if (current.includes(id)) {
        return current.filter(uId => uId !== id);
      } else {
        return [...current, id];
      }
    });
  }

  onViewDetails(user: UserItem) {
    this.viewUser.emit(user);
  }

  openBulkEmailModal() {
    this.isBulkEmailModalOpen.set(true);
  }

  closeBulkEmailModal() {
    this.isBulkEmailModalOpen.set(false);
  }
}
