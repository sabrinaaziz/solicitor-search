import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { SolicitorService } from '../../services/solicitor.service';
import { SearchHistorySummaryDto, SearchResultDto } from '../../models/solicitor.model';
import { ResultsGridComponent } from '../results-grid/results-grid.component';

@Component({
  selector: 'app-history',
  imports: [DatePipe, ResultsGridComponent],
  templateUrl: './history.component.html',
  styleUrl: './history.component.scss'
})
export class HistoryComponent implements OnInit {
  private readonly svc = inject(SolicitorService);

  readonly summaries = signal<SearchHistorySummaryDto[]>([]);
  readonly selected = signal<SearchResultDto | null>(null);
  readonly selectedId = signal<number | null>(null);
  readonly loading = signal(false);
  readonly detailLoading = signal(false);
  readonly error = signal('');

  ngOnInit(): void {
    this.loading.set(true);
    this.svc.getHistory().subscribe({
      next: h => { this.summaries.set(h); this.loading.set(false); },
      error: (e: Error) => { this.error.set('Could not load history: ' + e.message); this.loading.set(false); }
    });
  }

  loadDetail(id: number): void {
    this.selected.set(null);
    this.selectedId.set(id);
    this.detailLoading.set(true);
    this.svc.getHistoryById(id).subscribe({
      next: r => { this.selected.set(r); this.detailLoading.set(false); },
      error: (e: Error) => { this.error.set(e.message); this.detailLoading.set(false); }
    });
  }
}
