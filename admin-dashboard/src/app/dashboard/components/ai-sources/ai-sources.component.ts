import { Component, signal, computed, inject, OnInit } from '@angular/core';
import { CommonModule, NgClass } from '@angular/common';

export interface AiSourceItem {
  id: number;
  topicName: string;
  sourceName: string;
  sourceUrl: string;
  requests: number;
  roadmaps: number;
  sourceType: 'Official' | 'Trusted' | 'Educational';
}

import { DropdownComponent } from '../../../shared/components/dropdown/dropdown.component';
import { SpinnerComponent } from '../../../shared/components/spinner/spinner.component';
import { AdminApiService } from '../../../services/admin-api.service';

@Component({
  selector: 'app-ai-sources',
  templateUrl: './ai-sources.component.html',
  imports: [CommonModule, NgClass, DropdownComponent, SpinnerComponent],
  standalone: true,
  host: { class: 'w-full' }
})
export class AiSourcesComponent implements OnInit {
  private readonly api = inject(AdminApiService);

  // Assets
  readonly imgVuesaxLinearSearchNormal = 'assets/b2567c6c0dda4e518cd25e6372b73eb82c2487be.svg';
  readonly imgVuesaxLinearArrowRight1 = 'assets/91fc72068fc071b4d1ae1eeb5451f12b5851f6fe.svg';
  readonly imgVuesaxLinearArrow3 = 'assets/bd386661b4e441c711b213fbcfc4f89db18eef26.svg';
  readonly imgVuesaxLinearPaperclip2 = 'assets/7b0a71205ea14590b96ea47ca3c086f7b75c2cb6.svg';
  readonly imgVuesaxLinearEdit2      = 'assets/ce064f49dd9c858c53bc7888f155009012c45e84.svg';
  readonly imgVuesaxLinearClose      = 'assets/1331a9e399ea56d351fc93c698267dc03cd87589.svg';

  // AI Sources Search and Filters State
  readonly aiSourcesSearch = signal('');
  readonly aiSourcesTypeFilter = signal<'all' | 'Official' | 'Trusted' | 'Educational'>('all');
  readonly aiSourcesSortBy = signal<'requests' | 'roadmaps' | 'none'>('none');
  readonly aiSourcesSortDir = signal<'asc' | 'desc'>('desc');
  readonly aiSourcesCurrentPage = signal<number>(1);
  readonly aiSourcesPerPage = 6;

  readonly sourceTypeOptions = [
    { label: 'Source Type: All', value: 'all' },
    { label: 'Official', value: 'Official' },
    { label: 'Trusted', value: 'Trusted' },
    { label: 'Educational', value: 'Educational' }
  ];
  
  // Modal editing state
  readonly selectedSourceForEdit = signal<AiSourceItem | null>(null);
  readonly editModalUrl = signal<string>('');
  readonly editModalType = signal<'Official' | 'Trusted' | 'Educational'>('Official');

  readonly aiSourcesList = signal<AiSourceItem[]>([]);
  readonly loading = signal(true);;

  ngOnInit() {
    this.loadAiSources();
  }

  private loadAiSources() {
    this.loading.set(true);
    this.api.getAiSources().subscribe({
      next: res => { this.aiSourcesList.set(res.items as AiSourceItem[]); this.loading.set(false); },
      error: () => this.loading.set(false)
    });
  }

  // Computed properties for AI Sources stats
  readonly aiSourcesStats = computed(() => {
    const list = this.aiSourcesList();
    
    let topTopic = 'None';
    if (list.length > 0) {
      const sorted = [...list].sort((a, b) => b.requests - a.requests);
      topTopic = sorted[0].topicName;
    }

    return {
      totalTopics: new Set(list.map(s => s.topicName)).size,
      official: list.filter(s => s.sourceType === 'Official').length,
      trusted: list.filter(s => s.sourceType === 'Trusted').length,
      topTopic
    };
  });

  // Filtered & Sorted AI Sources List
  readonly filteredAiSources = computed(() => {
    let list = [...this.aiSourcesList()];
    
    const search = this.aiSourcesSearch().toLowerCase().trim();
    if (search) {
      list = list.filter(s => 
        s.topicName.toLowerCase().includes(search) ||
        s.sourceName.toLowerCase().includes(search)
      );
    }
    
    const type = this.aiSourcesTypeFilter();
    if (type !== 'all') {
      list = list.filter(s => s.sourceType === type);
    }
    
    const sortBy = this.aiSourcesSortBy();
    const sortDir = this.aiSourcesSortDir();
    if (sortBy !== 'none') {
      list.sort((a, b) => {
        const valA = a[sortBy];
        const valB = b[sortBy];
        return sortDir === 'asc' ? valA - valB : valB - valA;
      });
    }
    
    return list;
  });

  readonly paginatedAiSources = computed(() => {
    const list = this.filteredAiSources();
    const startIndex = (this.aiSourcesCurrentPage() - 1) * this.aiSourcesPerPage;
    return list.slice(startIndex, startIndex + this.aiSourcesPerPage);
  });

  readonly aiSourcesTotalPages = computed(() => {
    const totalItems = this.filteredAiSources().length;
    return Math.max(1, Math.ceil(totalItems / this.aiSourcesPerPage));
  });

  readonly aiSourcesPageNumbers = computed(() => {
    const total = this.aiSourcesTotalPages();
    return Array.from({ length: total }, (_, i) => i + 1);
  });

  setAiSourcesPage(page: number) {
    if (page >= 1 && page <= this.aiSourcesTotalPages()) {
      this.aiSourcesCurrentPage.set(page);
    }
  }

  toggleAiSourcesSort(column: 'requests' | 'roadmaps') {
    const current = this.aiSourcesSortBy();
    const dir = this.aiSourcesSortDir();
    if (current === column) {
      this.aiSourcesSortDir.set(dir === 'asc' ? 'desc' : 'asc');
    } else {
      this.aiSourcesSortBy.set(column);
      this.aiSourcesSortDir.set('desc');
    }
  }

  openEditSourceModal(source: AiSourceItem) {
    this.selectedSourceForEdit.set(source);
    this.editModalUrl.set(source.sourceUrl);
    this.editModalType.set(source.sourceType === 'Educational' ? 'Official' : source.sourceType);
  }

  closeEditSourceModal() {
    this.selectedSourceForEdit.set(null);
    this.editModalUrl.set('');
  }

  saveEditSourceModal() {
    const source = this.selectedSourceForEdit();
    if (!source) return;
    const newUrl = this.editModalUrl().trim();
    const newType = this.editModalType();

    this.api.updateAiSource(source.id, { sourceUrl: newUrl, sourceType: newType }).subscribe(() => {
      this.loadAiSources();
      this.closeEditSourceModal();
    });
  }
}
