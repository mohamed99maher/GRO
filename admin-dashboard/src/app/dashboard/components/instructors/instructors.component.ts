import { Component, signal, computed, inject, OnInit } from '@angular/core';
import { CommonModule, NgClass } from '@angular/common';

type AiStatus = 'Approved' | 'Rejected' | 'Pending';
type AdminAction = 'In Review' | 'Approved' | 'Rejected';
type IdentityStatus = 'verified' | 'failed' | 'pending';

interface InstructorApplication {
  id: number;
  name: string;
  email: string;
  date: string;
  aiScore: number;
  aiStatus: AiStatus;
  identityStatus: IdentityStatus;
  adminAction: AdminAction;
  avatarUrl: string;
}

import { DropdownComponent } from '../../../shared/components/dropdown/dropdown.component';
import { SpinnerComponent } from '../../../shared/components/spinner/spinner.component';
import { AdminApiService, InstructorApplicationDetailDto } from '../../../services/admin-api.service';

@Component({
  selector: 'app-instructors',
  templateUrl: './instructors.component.html',
  imports: [CommonModule, NgClass, DropdownComponent, SpinnerComponent],
  standalone: true,
  host: { class: 'w-full' }
})
export class InstructorsComponent implements OnInit {
  private readonly api = inject(AdminApiService);

  readonly selectedInstructorApp = signal<InstructorApplication | null>(null);
  readonly selectedAppDetail = signal<InstructorApplicationDetailDto | null>(null);
  readonly activeReviewTab = signal<'video' | 'documents'>('video');

  readonly imgUserAvatar = 'assets/9e8b842c14a04d7027e96eaba8efc9cb52d09d67.png';
  readonly imgVuesaxLinearSearchNormal = 'assets/b2567c6c0dda4e518cd25e6372b73eb82c2487be.svg';
  readonly imgInstructorVideoThumb = 'assets/7aaf76b249f735bf6917bdd7c5d18f33cfbf4c31.png';
  readonly imgAiLogoSmall          = 'assets/52734a33cefe303d55d11fb98f96b7c3337d2107.svg';
  readonly imgHeroExclamation      = 'assets/1914f32b15e83d7cd0787cf3b6e7f018c7df3f74.svg';
  readonly imgVuesaxPlay            = 'assets/fdfb1d809177f88447549d2fe866d699a4794b4b.svg';
  readonly imgVuesaxFwd10           = 'assets/43356991c27e5133124ce02fc7bab6c9872e441b.svg';
  readonly imgVuesaxBwd10           = 'assets/984f9bba4bcc8a3a31985d33a24ca7afe2ce1955.svg';
  readonly imgVuesaxMaximize        = 'assets/cc75c18a08860d13e785a443615da27b0a9cb52c.svg';
  readonly imgPdfIcon               = 'assets/b5fea421f5e7b5294ebcd434b67c4558c35ce769.svg';
  readonly imgImgBoxFill            = 'assets/387de436e31350dedd5ca282139d9db9199aa831.svg';
  readonly imgVideoIcon             = 'assets/8a3b6aaeba5797080ad3d512e412a7f7fd0defb8.svg';

  readonly instructorApplicationsList = signal<InstructorApplication[]>([]);
  readonly instructorSearch       = signal('');
  readonly instructorAiFilter     = signal<'all' | AiStatus>('all');
  readonly instructorAdminFilter  = signal<'all' | AdminAction>('all');
  readonly loading = signal(true);

  readonly aiStatusOptions = [
    { label: 'All AI Status', value: 'all' },
    { label: 'Approved', value: 'Approved' },
    { label: 'Pending', value: 'Pending' },
    { label: 'Rejected', value: 'Rejected' }
  ];

  readonly adminActionOptions = [
    { label: 'All Reviews', value: 'all' },
    { label: 'In Review', value: 'In Review' },
    { label: 'Approved', value: 'Approved' },
    { label: 'Rejected', value: 'Rejected' }
  ];

  ngOnInit() {
    this.loadApplications();
  }

  private loadApplications() {
    this.loading.set(true);
    this.api.getInstructorApplications().subscribe({
      next: res => { this.instructorApplicationsList.set(res.items as InstructorApplication[]); this.loading.set(false); },
      error: () => this.loading.set(false)
    });
  }

  readonly filteredInstructorApplications = computed(() => {
    const q = this.instructorSearch().toLowerCase();
    return this.instructorApplicationsList().filter(app => {
      const matchSearch = !q || app.name.toLowerCase().includes(q) || app.email.toLowerCase().includes(q);
      const matchAi     = this.instructorAiFilter()    === 'all' || app.aiStatus    === this.instructorAiFilter();
      const matchAdmin  = this.instructorAdminFilter() === 'all' || app.adminAction === this.instructorAdminFilter();
      return matchSearch && matchAi && matchAdmin;
    });
  });

  readonly instructorStats = computed(() => {
    const apps = this.instructorApplicationsList();
    return {
      total:      apps.length,
      pending:    apps.filter(a => a.adminAction === 'In Review').length,
      approved:   apps.filter(a => a.adminAction === 'Approved').length,
      rejected:   apps.filter(a => a.adminAction === 'Rejected').length,
      aiApproved: apps.filter(a => a.aiStatus === 'Approved').length,
      aiPending:  apps.filter(a => a.aiStatus === 'Pending').length,
      aiFlagged:  apps.filter(a => a.aiStatus === 'Rejected').length,
    };
  });

  readonly detailDocuments = computed(() => {
    const d = this.selectedAppDetail();
    if (!d) return [];
    return [
      { name: 'CV.pdf', url: d.cvPdfPath, icon: this.imgPdfIcon, size: 'N/A' },
      { name: 'Government ID.jpg', url: d.idCardImageUrl, icon: this.imgImgBoxFill, size: 'N/A' },
      { name: 'Selfie with ID.jpg', url: d.selfieWithIdImageUrl, icon: this.imgImgBoxFill, size: 'N/A' },
    ].filter(item => item.url);
  });

  getAiScoreColor(score: number): string {
    if (score >= 70) return '#0bac47';
    if (score >= 40) return '#ffc314';
    return '#ef4444';
  }

  viewInstructorApp(app: InstructorApplication) {
    this.selectedInstructorApp.set(app);
    this.selectedAppDetail.set(null);
    this.activeReviewTab.set('video');
    this.api.getInstructorApplicationDetail(app.id).subscribe(d => this.selectedAppDetail.set(d));
  }

  closeInstructorApp() {
    this.selectedInstructorApp.set(null);
    this.selectedAppDetail.set(null);
  }

  approveInstructor() {
    const app = this.selectedInstructorApp();
    if (!app) return;
    this.api.updateInstructorDecision(app.id, { decision: 'Accepted' }).subscribe(() => {
      this.instructorApplicationsList.update(list =>
        list.map(a => a.id === app.id ? { ...a, adminAction: 'Approved' as AdminAction } : a)
      );
      this.closeInstructorApp();
    });
  }

  rejectInstructor() {
    const app = this.selectedInstructorApp();
    if (!app) return;
    this.api.updateInstructorDecision(app.id, { decision: 'Rejected' }).subscribe(() => {
      this.instructorApplicationsList.update(list =>
        list.map(a => a.id === app.id ? { ...a, adminAction: 'Rejected' as AdminAction } : a)
      );
      this.closeInstructorApp();
    });
  }
}
