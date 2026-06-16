import { Component, OnInit } from '@angular/core';
import { SolicitorService } from '../../services/solicitor.service';
import { SearchHistorySummaryDto, SearchResultDto } from '../../models/solicitor.model';

@Component({
  selector: 'app-history',
  templateUrl: './history.component.html',
  styleUrls: ['./history.component.scss']
})
export class HistoryComponent implements OnInit {
  summaries: SearchHistorySummaryDto[] = [];
  selected: SearchResultDto | null = null;
  loading = false;
  detailLoading = false;
  error = '';
  selectedId: number | null = null;

  constructor(private svc: SolicitorService) {}

  ngOnInit(): void {
    this.loading = true;
    this.svc.getHistory().subscribe({
      next: h => { this.summaries = h; this.loading = false; },
      error: (e: Error) => { this.error = 'Could not load history: ' + e.message; this.loading = false; }
    });
  }

  loadDetail(id: number): void {
    this.selected = null;
    this.selectedId = id;
    this.detailLoading = true;
    this.svc.getHistoryById(id).subscribe({
      next: r => { this.selected = r; this.detailLoading = false; },
      error: (e: Error) => { this.error = e.message; this.detailLoading = false; }
    });
  }
}
