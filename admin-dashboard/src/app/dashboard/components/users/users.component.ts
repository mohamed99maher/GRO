import { Component, signal, inject } from '@angular/core';
import { CommonModule, NgClass } from '@angular/common';

import { UserListComponent, UserItem } from './components/user-list/user-list.component';
import { UserDetailsComponent } from './components/user-details/user-details.component';
import { AdminApiService, UserDetailDto } from '../../../services/admin-api.service';

@Component({
  selector: 'app-users',
  templateUrl: './users.component.html',
  imports: [
    CommonModule,
    UserListComponent,
    UserDetailsComponent
  ],
  standalone: true,
  host: { class: 'w-full' }
})
export class UsersComponent {
  private readonly api = inject(AdminApiService);

  readonly selectedUserForView = signal<UserItem | null>(null);
  readonly selectedUserDetail = signal<UserDetailDto | null>(null);

  viewUserDetails(user: UserItem) {
    this.selectedUserForView.set(user);
    this.api.getUserDetail(user.id).subscribe(d => this.selectedUserDetail.set(d));
  }

  closeUserDetails() {
    this.selectedUserForView.set(null);
    this.selectedUserDetail.set(null);
  }
}
