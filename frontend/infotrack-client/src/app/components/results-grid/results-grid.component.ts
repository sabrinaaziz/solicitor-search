import { Component, Input } from '@angular/core';
import { SearchResultDto, Solicitor } from '../../models/solicitor.model';

@Component({
  selector: 'app-results-grid',
  templateUrl: './results-grid.component.html',
  styleUrls: ['./results-grid.component.scss']
})
export class ResultsGridComponent {
  @Input() result!: SearchResultDto;

  activeTab: 'report' | 'raw' = 'report';
  filterText = '';
  filterLocation = '';
  sortField: keyof Solicitor = 'name';
  sortDir: 'asc' | 'desc' = 'asc';

  get filtered(): Solicitor[] {
    const txt = this.filterText.toLowerCase();
    const loc = this.filterLocation;
    return (this.result?.solicitors ?? [])
      .filter(s =>
        (!txt || s.name.toLowerCase().includes(txt) ||
                 (s.address ?? '').toLowerCase().includes(txt)) &&
        (!loc || s.location === loc)
      )
      .sort((a, b) => {
        const va = String(a[this.sortField] ?? '');
        const vb = String(b[this.sortField] ?? '');
        const cmp = va.localeCompare(vb, undefined, { numeric: true });
        return this.sortDir === 'asc' ? cmp : -cmp;
      });
  }

  get uniqueLocations(): string[] {
    return [...new Set((this.result?.solicitors ?? []).map(s => s.location))].sort();
  }

  get ratedSolicitors(): Solicitor[] {
    return (this.result?.solicitors ?? []).filter(s => s.rating != null);
  }

  byLocation(loc: string): Solicitor[] {
    return (this.result?.solicitors ?? []).filter(s => s.location === loc);
  }

  toggleSort(field: keyof Solicitor): void {
    if (this.sortField === field) {
      this.sortDir = this.sortDir === 'asc' ? 'desc' : 'asc';
    } else {
      this.sortField = field;
      this.sortDir = 'asc';
    }
  }

  sortIcon(field: keyof Solicitor): string {
    if (this.sortField !== field) { return '⇅'; }
    return this.sortDir === 'asc' ? '↑' : '↓';
  }

  starsFor(rating: number | undefined): string {
    if (!rating) { return ''; }
    const normalized = Math.min(Math.round(rating / 1000), 5);
    return '★'.repeat(normalized) + '☆'.repeat(5 - normalized);
  }
}
