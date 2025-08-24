import { Component, Input } from '@angular/core';
import { NewsItem } from '../../../core/models/news.model';

@Component({
  selector: 'app-news-list',
  templateUrl: './news-list.component.html',
  styleUrls: ['./news-list.component.css']
})
export class NewsListComponent {
    @Input() items: NewsItem[] = [];
    
    trackById = (_: number, n: NewsItem) => n.id;
    trackBySymbol = (_: number, s: string) => s;
    splitSymbols(s: string | null | undefined): string[]{ return (s||'').split(',').map(x=>x.trim()).filter(Boolean); }
}
