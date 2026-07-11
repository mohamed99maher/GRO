import {
  Component,
  input,
  output,
  signal,
  computed,
  viewChild,
  ElementRef,
  inject,
  effect,
  OnDestroy,
} from '@angular/core';
import Hls from 'hls.js';
import { CourseService } from '../../../core/services/Course/course-service';
import { AuthService } from '../../../core/services/auth.service';
import { StudentProgressService } from '../../../core/services/StudentProgress/student-progress-service';

@Component({
  selector: 'app-course-video',
  imports: [],
  templateUrl: './course-video.html',
  styleUrl: './course-video.css',
})
export class CourseVideoComponent implements OnDestroy {
  readonly lectureId = input<number>(0);
  readonly courseId = input<number>(0);
  readonly lessonCompleted = output<number>();

  readonly videoUrl = signal<string | null>(null);
  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);

  readonly courseService = inject(CourseService);
  readonly authService = inject(AuthService);
  readonly studentProgressService = inject(StudentProgressService);

  readonly videoPlayer = viewChild<ElementRef<HTMLVideoElement>>('videoPlayer');

  private hls: Hls | null = null;

  readonly isPlaying = signal(false);
  readonly currentTime = signal(0);
  readonly duration = signal(0);
  readonly volume = signal(1);
  readonly isMuted = signal(false);
  readonly isFullscreen = signal(false);
  readonly playbackRate = signal(1);

  readonly hasVideo = computed(() => !!this.videoUrl());

  private animationFrameId: number | null = null;

  constructor() {
    effect(() => {
      const id = this.lectureId();
      if (id > 0) {
        this.fetchVideo(id);
      } else {
        this.destroyPlayer();
        this.videoUrl.set(null);
        this.isLoading.set(false);
        this.errorMessage.set(null);
      }
    });

    effect(() => {
      const url = this.videoUrl();
      const video = this.videoPlayer();
      if (url && video) {
        requestAnimationFrame(() => {
          this.initializePlayer();
        });
      } else if (!url) {
        this.destroyPlayer();
      }
    });
  }

  private fetchVideo(id: number): void {
    this.destroyPlayer();
    this.isLoading.set(true);
    this.errorMessage.set(null);
    this.videoUrl.set(null);
    this.isPlaying.set(false);
    this.currentTime.set(0);
    this.duration.set(0);

    this.courseService.GetLectureVideoUrl(id).subscribe({
      next: (res) => {
        this.videoUrl.set(res.data);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Failed to load video. Please try again.');
        this.isLoading.set(false);
      },
    });
  }

  private initializePlayer(): void {
    this.destroyPlayer();

    const url = this.videoUrl();
    const video = this.videoPlayer()?.nativeElement;
    if (!url || !video) return;

    if (Hls.isSupported()) {
      const hls = new Hls();
      hls.loadSource(url);
      hls.attachMedia(video);
      hls.on(Hls.Events.MANIFEST_PARSED, () => {
        this.duration.set(video.duration || 0);
        video.play().catch(() => {});
        this.isPlaying.set(true);
        this.startTimeUpdate();
      });
      this.hls = hls;
    } else if (video.canPlayType('application/vnd.apple.mpegurl')) {
      video.src = url;
    } else {
      video.src = url;
    }
  }

  private destroyPlayer(): void {
    if (this.hls) {
      this.hls.destroy();
      this.hls = null;
    }
  }

  ngOnDestroy(): void {
    this.destroyPlayer();
  }

  onLoadedMetadata(): void {
    const video = this.videoPlayer()?.nativeElement;
    if (video) {
      this.duration.set(video.duration || 0);
    }
  }

  onEnded(): void {
    this.isPlaying.set(false);
    this.stopTimeUpdate();
    if (this.authService.isLoggedIn() && this.courseId() > 0 && this.lectureId() > 0) {
      this.studentProgressService.markLessonComplete(this.courseId(), this.lectureId()).subscribe(() => {
        this.lessonCompleted.emit(this.lectureId());
      });
    }
  }

  onTimeUpdate(): void {
    const video = this.videoPlayer()?.nativeElement;
    if (video) {
      this.currentTime.set(video.currentTime || 0);
    }
  }

  togglePlay(): void {
    const video = this.videoPlayer()?.nativeElement;
    if (!video) return;
    if (video.paused) {
      video.play();
      this.isPlaying.set(true);
      this.startTimeUpdate();
    } else {
      video.pause();
      this.isPlaying.set(false);
      this.stopTimeUpdate();
    }
  }

  startTimeUpdate(): void {
    const tick = () => {
      this.onTimeUpdate();
      this.animationFrameId = requestAnimationFrame(tick);
    };
    this.animationFrameId = requestAnimationFrame(tick);
  }

  stopTimeUpdate(): void {
    if (this.animationFrameId !== null) {
      cancelAnimationFrame(this.animationFrameId);
      this.animationFrameId = null;
    }
  }

  seek(event: MouseEvent, progressBar: HTMLDivElement): void {
    const video = this.videoPlayer()?.nativeElement;
    if (!video) return;
    const rect = progressBar.getBoundingClientRect();
    const ratio = Math.max(0, Math.min(1, (event.clientX - rect.left) / rect.width));
    if (isFinite(video.duration)) video.currentTime = ratio * video.duration;
  }

  skip(seconds: number): void {
    const video = this.videoPlayer()?.nativeElement;
    if (!video) return;
    if (isFinite(video.duration))
      video.currentTime = Math.max(0, Math.min(video.duration, video.currentTime + seconds));
  }

  setVolume(event: Event): void {
    const value = parseFloat((event.target as HTMLInputElement).value);
    const video = this.videoPlayer()?.nativeElement;
    if (!video) return;
    video.volume = value;
    this.volume.set(value);
    this.isMuted.set(value === 0);
  }

  toggleMute(): void {
    const video = this.videoPlayer()?.nativeElement;
    if (!video) return;
    if (this.isMuted()) {
      video.muted = false;
      video.volume = this.volume();
      this.isMuted.set(false);
    } else {
      video.muted = true;
      this.isMuted.set(true);
    }
  }

  cyclePlaybackRate(): void {
    const rates = [0.5, 1, 1.5, 2];
    const video = this.videoPlayer()?.nativeElement;
    if (!video) return;
    const idx = rates.indexOf(this.playbackRate());
    const next = rates[(idx + 1) % rates.length];
    video.playbackRate = next;
    this.playbackRate.set(next);
  }

  toggleFullscreen(): void {
    const video = this.videoPlayer()?.nativeElement;
    if (!video) return;
    if (document.fullscreenElement) {
      document.exitFullscreen();
      this.isFullscreen.set(false);
    } else {
      video.requestFullscreen();
      this.isFullscreen.set(true);
    }
  }

  get progressPercent(): number {
    if (!this.duration()) return 0;
    return Math.min((this.currentTime() / this.duration()) * 100, 100);
  }

  formatTime(seconds: number): string {
    const m = Math.floor(seconds / 60);
    const s = Math.floor(seconds % 60);
    return `${m}:${s.toString().padStart(2, '0')}`;
  }
}
