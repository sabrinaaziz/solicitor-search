import { Component, computed, input, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { SearchResultDto, Solicitor } from '../../models/solicitor.model';

@Component({
  selector: 'app-results-grid',
  imports: [FormsModule, DecimalPipe],
  templateUrl: './results-grid.component.html',
  styleUrl: './results-grid.component.scss'
})
export class ResultsGridComponent {
  readonly result = input.required<SearchResultDto>();

  readonly activeTab = signal<'report' | 'raw'>('report');
  readonly filterText = signal('');
  readonly filterLocation = signal('');
  readonly sortField = signal<keyof Solicitor>('name');
  readonly sortDir = signal<'asc' | 'desc'>('asc');

  private readonly solicitors = computed(() => this.result().solicitors ?? []);

  readonly uniqueLocations = computed(() =>
    [...new Set(this.solicitors().map(s => s.location))].sort()
  );

  /** Solicitors grouped by location, for the Report tab. */
  readonly byLocation = computed(() => {
    const groups = new Map<string, Solicitor[]>();
    for (const s of this.solicitors()) {
      const list = groups.get(s.location);
      if (list) { list.push(s); } else { groups.set(s.location, [s]); }
    }
    return groups;
  });

  readonly filtered = computed(() => {
    const txt = this.filterText().toLowerCase();
    const loc = this.filterLocation();
    const field = this.sortField();
    const dir = this.sortDir();
    return this.solicitors()
      .filter(s =>
        (!txt || s.name.toLowerCase().includes(txt) ||
                 (s.address ?? '').toLowerCase().includes(txt)) &&
        (!loc || s.location === loc)
      )
      .sort((a, b) => {
        const va = String(a[field] ?? '');
        const vb = String(b[field] ?? '');
        const cmp = va.localeCompare(vb, undefined, { numeric: true });
        return dir === 'asc' ? cmp : -cmp;
      });
  });

  toggleSort(field: keyof Solicitor): void {
    if (this.sortField() === field) {
      this.sortDir.update(d => d === 'asc' ? 'desc' : 'asc');
    } else {
      this.sortField.set(field);
      this.sortDir.set('asc');
    }
  }

  sortIcon(field: keyof Solicitor): string {
    if (this.sortField() !== field) { return '⇅'; }
    return this.sortDir() === 'asc' ? '↑' : '↓';
  }
}
