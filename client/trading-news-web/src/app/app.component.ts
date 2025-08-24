import { Component, OnInit } from '@angular/core';
import { NewsItem } from './core/models/news.model';
import { NewsService } from './core/services/news.service';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent {
  title = 'Trading News';    
  latest$: Observable<NewsItem[]>;
  all$: Observable<NewsItem[]>;

  constructor(private news: NewsService) {
    this.latest$ = this.news.getLatestLive();

    this.all$ = this.news.getAll();
  }
   onSearch(t: string) {
    const q = (t ?? '').trim();
    this.all$ = q ? this.news.search(q) : this.news.getAll();
  }

  onByInstrument(n: string) {
    const ins = (n ?? '').trim();
    this.all$ = ins ? this.news.byInstrument(ins, 10) : this.news.getAll();
  }
}
