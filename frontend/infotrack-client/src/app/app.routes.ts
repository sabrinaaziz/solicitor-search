import { Routes } from '@angular/router';
import { SearchPanelComponent } from './components/search-panel/search-panel.component';
import { HistoryComponent } from './components/history/history.component';

export const routes: Routes = [
  { path: '', component: SearchPanelComponent },
  { path: 'history', component: HistoryComponent },
  { path: '**', redirectTo: '' }
];
