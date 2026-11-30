import { Component, OnInit, inject, signal } from '@angular/core';
import { SolicitorService } from '../../services/solicitor.service';
import { SearchResultDto } from '../../models/solicitor.model';
import { ResultsGridComponent } from '../results-grid/results-grid.component';

const FALLBACK_LOCATIONS = ['London', 'Birmingham', 'Leeds', 'Manchester', 'Sheffield', 'Bradford', 'Liverpool', 'Bristol'];

@Component({
  selector: 'app-search-panel',
  imports: [ResultsGridComponent],
  templateUrl: './search-panel.component.html',
  styleUrl: './search-panel.component.scss'
})
export class SearchPanelComponent implements OnInit {
  private readonly svc = inject(SolicitorService);

  readonly locations = signal<string[]>([]);
  readonly loading = signal(false);
  readonly error = signal('');
  readonly result = signal<SearchResultDto | null>(null);

  ngOnInit(): void {
    this.svc.getDefaultLocations().subscribe({
      next: locs => this.locations.set([...locs]),
      error: () => this.locations.set([...FALLBACK_LOCATIONS])
    });
  }

  addLocation(input: HTMLInputElement): void {
    const loc = input.value.trim();
    input.value = '';
    if (!loc || this.locations().includes(loc)) { return; }
    this.locations.update(locs => [...locs, loc]);
  }

  removeLocation(loc: string): void {
    this.locations.update(locs => locs.filter(l => l !== loc));
  }

  runSearch(): void {
    if (!this.locations().length) { return; }
    this.loading.set(true);
    this.error.set('');
    this.result.set(null);

    this.svc.search(this.locations()).subscribe({
      next: res => {
        this.result.set(res);
        this.loading.set(false);
      },
      error: err => {
        this.error.set('Scrape failed — is the API running? ' + (err?.message ?? ''));
        this.loading.set(false);
      }
    });
  }
}
