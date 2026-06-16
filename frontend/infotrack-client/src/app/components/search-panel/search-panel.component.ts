import { Component, OnInit } from '@angular/core';
import { SolicitorService } from '../../services/solicitor.service';
import { SearchResultDto } from '../../models/solicitor.model';

@Component({
  selector: 'app-search-panel',
  templateUrl: './search-panel.component.html',
  styleUrls: ['./search-panel.component.scss']
})
export class SearchPanelComponent implements OnInit {
  locations: string[] = [];
  newLocation = '';
  loading = false;
  error = '';
  result: SearchResultDto | null = null;

  constructor(private svc: SolicitorService) {}

  ngOnInit(): void {
    this.svc.getDefaultLocations().subscribe({
      next: locs => this.locations = [...locs],
      error: () => {
        this.locations = ['London','Birmingham','Leeds','Manchester','Sheffield','Bradford','Liverpool','Bristol'];
      }
    });
  }

  addLocation(): void {
    const loc = this.newLocation.trim();
    if (!loc || this.locations.includes(loc)) { this.newLocation = ''; return; }
    this.locations = [...this.locations, loc];
    this.newLocation = '';
  }

  removeLocation(loc: string): void {
    this.locations = this.locations.filter(l => l !== loc);
  }

  onKeydown(e: KeyboardEvent): void {
    if (e.key === 'Enter') { this.addLocation(); }
  }

  runSearch(): void {
    if (!this.locations.length) { return; }
    this.loading = true;
    this.error = '';
    this.result = null;

    this.svc.search(this.locations).subscribe({
        next: res => {
            this.result = res; this.loading = false;
            console.log("this.result",this.result)
        },
      error: err => {
        this.error = 'Scrape failed — is the API running? ' + (err?.message ?? '');
        this.loading = false;
      }
    });
  }
}
