import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { RouterModule, Routes } from '@angular/router';

import { AppComponent } from './app.component';
import { SearchPanelComponent } from './components/search-panel/search-panel.component';
import { ResultsGridComponent } from './components/results-grid/results-grid.component';
import { HistoryComponent } from './components/history/history.component';
import { LocationFilterPipe } from './shared/pipes';

const routes: Routes = [
  { path: '', component: SearchPanelComponent },
  { path: 'history', component: HistoryComponent },
  { path: '**', redirectTo: '' }
];

@NgModule({
  declarations: [
    AppComponent,
    SearchPanelComponent,
    ResultsGridComponent,
    HistoryComponent,
    LocationFilterPipe
  ],
  imports: [
    BrowserModule,
    HttpClientModule,
    FormsModule,
    RouterModule.forRoot(routes)
  ],
  bootstrap: [AppComponent]
})
export class AppModule {}
