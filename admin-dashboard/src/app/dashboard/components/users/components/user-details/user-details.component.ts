import { Component, Input, Output, EventEmitter, signal, computed, effect } from '@angular/core';
import { CommonModule, NgClass } from '@angular/common';
import { UserItem } from '../user-list/user-list.component';
import { UserDetailDto } from '../../../../../services/admin-api.service';

export interface CertificateItem {
  name: string;
  size: string;
}

export interface UserRoadmapItem {
  name: string;
  progress: number;
}

export interface LearningCourseItem {
  name: string;
  progress: number;
  status: 'In Progress' | 'Completed' | 'Not Started';
  certificate: 'Pending' | 'Approved' | 'Certified' | 'Not Started';
}

export interface FeedbackItem {
  courseName: string;
  reviewer: string;
  comment: string;
  timeAgo: string;
  rating: number;
  likes: number;
}

export interface CourseProfileItem {
  name: string;
  category: string;
  studentsCount: number;
  rating: number | null;
  lastUpdated: string;
  status: 'In Review' | 'RC - Changes' | 'Approve' | 'Reject';
}

export interface InstructorDocument {
  label: string;
  url: string;
  type: 'pdf' | 'image';
}

@Component({
  selector: 'app-user-details',
  templateUrl: './user-details.component.html',
  imports: [CommonModule, NgClass],
  standalone: true,
  host: { class: 'w-full' }
})
export class UserDetailsComponent {
  @Input() user!: UserItem | null;
  private readonly _userDetail = signal<UserDetailDto | null>(null);

  @Input() set userDetail(value: UserDetailDto | null) {
    this._userDetail.set(value);
    if (value) {
      this.userCertificates.set(value.certificates || []);
      this.userRoadmaps.set(value.roadmaps || []);
      this.userLearningCourses.set((value.learningCourses || []) as LearningCourseItem[]);
      this.userFeedbacks.set(value.feedbacks || []);
      this.instructorCourses.set(value.instructorCourses || []);
      this.instructorDemoVideo.set(value.demoVideoUrl ?? null);
      this.instructorScreeningReason.set(value.screeningReason ?? null);
      this.instructorBriefBio.set(value.briefBio ?? null);
      this.instructorQualificationScore.set(value.qualificationScore ?? null);
      const docs: InstructorDocument[] = [];
      if (value.cvPdfPath) docs.push({ label: 'CV', url: value.cvPdfPath, type: 'pdf' });
      if (value.idCardImageUrl) docs.push({ label: 'ID Card', url: value.idCardImageUrl, type: 'image' });
      if (value.selfieWithIdImageUrl) docs.push({ label: 'Selfie with ID', url: value.selfieWithIdImageUrl, type: 'image' });
      this.instructorDocuments.set(docs);
    } else {
      this.userCertificates.set([]);
      this.userRoadmaps.set([]);
      this.userLearningCourses.set([]);
      this.userFeedbacks.set([]);
      this.instructorCourses.set([]);
      this.instructorDemoVideo.set(null);
      this.instructorDocuments.set([]);
      this.instructorScreeningReason.set(null);
      this.instructorBriefBio.set(null);
      this.instructorQualificationScore.set(null);
    }
  }

  get userDetail(): UserDetailDto | null {
    return this._userDetail();
  }

  @Output() back = new EventEmitter<void>();

  // State
  readonly activeDetailTab = signal<'overview' | 'learning' | 'feedback' | 'profile'>('overview');
  readonly instructorProfileSubTab = signal<'video' | 'documents'>('video');
  readonly feedbackSearch = signal<string>('');

  // Figma Assets
  readonly imgTeenyiconsPdfSolid = 'assets/b5fea421f5e7b5294ebcd434b67c4558c35ce769.svg';
  readonly imgStar = 'assets/632ae86be89414ba75c3d1bddc3e82bd3f786c74.svg';
  readonly imgVuesaxLinearBag = 'assets/1dc0b1403cdf4d0d9117421ab7caa86f5aa04911.svg';
  readonly imgImage4 = 'assets/6527c2d770fe93e68d61223a8eca985f58bba6d7.png';
  readonly imgInstructorVideoThumb = 'assets/7aaf76b249f735bf6917bdd7c5d18f33cfbf4c31.png';
  readonly imgVuesaxLinearPlay = "assets/fdfb1d809177f88447549d2fe866d699a4794b4b.svg";
  readonly imgVuesaxLinearPlay1 = "assets/870dfa8e1987080fe9b8da86dc7ec2be92a03695.svg";
  readonly imgVuesaxLinearVolumeHigh = "assets/2978b3885021f115d7a60afc096ee354f2df53f6.svg";
  readonly imgVuesaxLinearForward10Seconds = "assets/1b4264e8519ca56b7f2d5145eadd3b0d5d8965dc.svg";
  readonly imgVuesaxLinearBackward10Seconds = "assets/d60d719e6e81b39f40c0b966a317b7011f5f2e19.svg";
  readonly imgVuesaxLinearSubtitle = "assets/1fb03f48cda17c0abb8ed50f6ea12a7321d2347a.svg";
  readonly imgVuesaxLinearSetting2 = "assets/1d95668edff87dcdc27385dce867cda279c9f4b1.svg";
  readonly imgVuesaxLinearMaximize4 = "assets/eeead454e73a409d82900875d86c9a85671e4bd7.svg";
  readonly imgPdfIcon               = 'assets/b5fea421f5e7b5294ebcd434b67c4558c35ce769.svg';
  readonly imgVuesaxLinearSearchNormal = 'assets/b2567c6c0dda4e518cd25e6372b73eb82c2487be.svg';
  readonly imgVuesaxLinearArrowRight1 = 'assets/91fc72068fc071b4d1ae1eeb5451f12b5851f6fe.svg';
  readonly imgVuesaxLinearArrow3 = 'assets/bd386661b4e441c711b213fbcfc4f89db18eef26.svg';

  // Instructor profile table state
  readonly instructorProfileSearch = signal('');
  readonly instructorProfileStatusFilter = signal<'all' | 'published' | 'pending'>('all');
  readonly instructorProfileSortBy = signal<'students' | 'none'>('none');
  readonly instructorProfileSortDir = signal<'asc' | 'desc'>('desc');
  readonly instructorProfileCurrentPage = signal<number>(1);
  readonly instructorProfilePerPage = 5;

  readonly userCertificates = signal<CertificateItem[]>([]);
  readonly userRoadmaps = signal<UserRoadmapItem[]>([]);
  readonly userLearningCourses = signal<LearningCourseItem[]>([]);
  readonly userFeedbacks = signal<FeedbackItem[]>([]);
  readonly instructorCourses = signal<CourseProfileItem[]>([]);

  readonly instructorDemoVideo = signal<string | null>(null);
  readonly instructorDocuments = signal<InstructorDocument[]>([]);
  readonly instructorScreeningReason = signal<string | null>(null);
  readonly instructorBriefBio = signal<string | null>(null);
  readonly instructorQualificationScore = signal<number | null>(null);

  // Computed Instructor Profile overview stats
  readonly instructorProfileStats = computed(() => {
    const list = this.instructorCourses();
    const inReview = list.filter(c => c.status === 'In Review').length;
    const total = list.length;
    const published = list.filter(c => c.status === 'Approve').length;
    const reject = list.filter(c => c.status === 'Reject').length;
    const totalEnrollments = list.reduce((sum, c) => sum + c.studentsCount, 0);

    return {
      inReview,
      total,
      published,
      reject,
      totalEnrollments
    };
  });

  // Filtered & Sorted Instructor Courses list
  readonly filteredInstructorCourses = computed(() => {
    let list = [...this.instructorCourses()];
    
    // Search
    const search = this.instructorProfileSearch().toLowerCase().trim();
    if (search) {
      list = list.filter(c => 
        c.name.toLowerCase().includes(search) ||
        c.category.toLowerCase().includes(search)
      );
    }
    
    // Status Filter (All, Published=Approve, Pending Review=In Review)
    const filter = this.instructorProfileStatusFilter();
    if (filter === 'published') {
      list = list.filter(c => c.status === 'Approve');
    } else if (filter === 'pending') {
      list = list.filter(c => c.status === 'In Review');
    }
    
    // Sorting
    const sortBy = this.instructorProfileSortBy();
    const sortDir = this.instructorProfileSortDir();
    if (sortBy === 'students') {
      list.sort((a, b) => {
        return sortDir === 'asc' ? a.studentsCount - b.studentsCount : b.studentsCount - a.studentsCount;
      });
    }
    
    return list;
  });

  // Paginated Instructor Courses
  readonly paginatedInstructorCourses = computed(() => {
    const list = this.filteredInstructorCourses();
    const startIndex = (this.instructorProfileCurrentPage() - 1) * this.instructorProfilePerPage;
    return list.slice(startIndex, startIndex + this.instructorProfilePerPage);
  });

  // Total pages
  readonly instructorCoursesTotalPages = computed(() => {
    const totalItems = this.filteredInstructorCourses().length;
    return Math.max(1, Math.ceil(totalItems / this.instructorProfilePerPage));
  });

  // Page Numbers
  readonly instructorCoursesPageNumbers = computed(() => {
    const total = this.instructorCoursesTotalPages();
    return Array.from({ length: total }, (_, i) => i + 1);
  });

  // Set page
  setInstructorCoursesPage(page: number) {
    if (page >= 1 && page <= this.instructorCoursesTotalPages()) {
      this.instructorProfileCurrentPage.set(page);
    }
  }

  // Toggle Sorting
  toggleInstructorCoursesSort() {
    const sortBy = this.instructorProfileSortBy();
    const dir = this.instructorProfileSortDir();
    if (sortBy === 'students') {
      this.instructorProfileSortDir.set(dir === 'asc' ? 'desc' : 'asc');
    } else {
      this.instructorProfileSortBy.set('students');
      this.instructorProfileSortDir.set('desc');
    }
  }

  // Feedback filter
  readonly filteredUserFeedbacks = computed(() => {
    const query = this.feedbackSearch().toLowerCase().trim();
    const list = this.userFeedbacks();
    if (!query) return list;
    return list.filter(f => 
      f.courseName.toLowerCase().includes(query) ||
      f.reviewer.toLowerCase().includes(query) ||
      f.comment.toLowerCase().includes(query)
    );
  });

  selectDetailTab(tab: 'overview' | 'learning' | 'feedback' | 'profile') {
    this.activeDetailTab.set(tab);
  }

  readonly userInitials = computed(() => {
    const name = this.user?.name || '';
    if (!name) return '';
    return name.slice(0, 2).toUpperCase();
  });

  onBack() {
    this.back.emit();
  }
}
