import { Component, OnInit, signal, computed, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { InstructorSidebar } from '../../shared/instructor-sidebar/instructor-sidebar';
import { InstructorNavItem } from '../../interfaces/instructor-nav-item';

interface Review {
  id: number;
  studentName: string;
  avatarUrl?: string;
  comment: string;
  rating: number;
  timeAgo: string;
}

@Component({
  selector: 'app-course-details',
  standalone: true,
  imports: [RouterLink, InstructorSidebar],
  templateUrl: './course-details.html',
  styleUrl: './course-details.css',
})
export class CourseDetailsComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  readonly sidebarCollapsed = signal(false);
  readonly courseId = signal<number | null>(null);

  // Mock data matching Figma design
  readonly courseName = signal('React Fundamentals');
  readonly lastUpdated = signal('Oct 12, 2023');
  
  readonly statsEnrolled = signal(10);
  readonly statsSaved = signal(10);
  readonly statsRating = signal(4.8);
  readonly statsRevenue = signal(2500);

  readonly activeTab = signal<'overview' | 'content' | 'settings'>('overview');
  readonly searchTerm = signal('');
  readonly selectedReviewIds = signal<Set<number>>(new Set());

  readonly reviews = signal<Review[]>([
    {
      id: 1,
      studentName: 'Lina Zhou',
      comment: 'I appreciated the hands-on approach and real-world examples presented throughout the course. It really helped solidify my understanding of the concepts.',
      rating: 4.9,
      timeAgo: '5h ago',
    },
    {
      id: 2,
      studentName: 'Sarah Connor',
      comment: 'Excellent explanations, very clear code walkthroughs. Highly recommend for developers switching to React.',
      rating: 4.8,
      timeAgo: '1d ago',
    }
  ]);

  readonly filteredReviews = computed(() => {
    const term = this.searchTerm().trim().toLowerCase();
    if (!term) return this.reviews();
    return this.reviews().filter(r => 
      r.studentName.toLowerCase().includes(term) || 
      r.comment.toLowerCase().includes(term)
    );
  });

  readonly isAllSelected = computed(() => {
    const visible = this.filteredReviews();
    if (visible.length === 0) return false;
    return visible.every(r => this.selectedReviewIds().has(r.id));
  });

  toggleSelectAll() {
    const current = this.selectedReviewIds();
    const visible = this.filteredReviews();
    const next = new Set<number>(current);
    
    if (this.isAllSelected()) {
      visible.forEach(r => next.delete(r.id));
    } else {
      visible.forEach(r => next.add(r.id));
    }
    this.selectedReviewIds.set(next);
  }

  toggleSelectReview(id: number) {
    const current = this.selectedReviewIds();
    const next = new Set<number>(current);
    if (next.has(id)) {
      next.delete(id);
    } else {
      next.add(id);
    }
    this.selectedReviewIds.set(next);
  }

  readonly isReplyModalOpen = signal(false);
  readonly modalTitle = signal('');
  readonly replyMessageText = signal('');
  readonly isAddingNewTemplate = signal(false);
  readonly newTemplateText = signal('');

  readonly savedReplies = signal<string[]>([
    "Thank you for your kind feedback!",
    "We're grateful for your support and encouragement.",
    "Your insights help us improve every day.",
    "Thanks for taking the time to share your thoughts!",
    "We appreciate your honest and thoughtful review.",
    "Your feedback motivates us to keep going strong.",
    "Thank you for helping us make better decisions.",
    "We’re thrilled to hear your positive experience!"
  ]);

  openReplyModal(studentName?: string) {
    if (studentName) {
      this.modalTitle.set(`Send Message to ${studentName}`);
    } else {
      const count = this.selectedReviewIds().size;
      this.modalTitle.set(`Send Message to ${count} ${count === 1 ? 'User' : 'Users'}`);
    }
    this.replyMessageText.set('');
    this.isAddingNewTemplate.set(false);
    this.newTemplateText.set('');
    this.isReplyModalOpen.set(true);
  }

  closeReplyModal() {
    this.isReplyModalOpen.set(false);
  }

  selectTemplate(template: string) {
    this.replyMessageText.set(template);
  }

  toggleAddNewTemplate() {
    this.isAddingNewTemplate.update(val => !val);
    this.newTemplateText.set('');
  }

  saveNewTemplate() {
    const text = this.newTemplateText().trim();
    if (text) {
      this.savedReplies.update(list => [text, ...list]);
      this.isAddingNewTemplate.set(false);
      this.newTemplateText.set('');
    }
  }

  sendReply() {
    console.log('Sending message:', this.replyMessageText());
    this.closeReplyModal();
    this.selectedReviewIds.set(new Set());
  }

  readonly navItems: InstructorNavItem[] = [
    { label: 'Dashboard', icon: 'dashboard', route: '/instructor/overview' },
    { label: 'My Courses', icon: 'courses', route: '/instructor/my-courses', active: true },
    { label: 'My Earnings', icon: 'earnings', route: '/instructor/earnings' },
    { label: 'Upload Course', icon: 'upload', route: '/instructor/dashboard' },
  ];

  ngOnInit() {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.courseId.set(Number(idParam));
    }
  }

  toggleSidebar() {
    this.sidebarCollapsed.update(c => !c);
  }

  selectTab(tab: 'overview' | 'content' | 'settings') {
    this.activeTab.set(tab);
  }
}
