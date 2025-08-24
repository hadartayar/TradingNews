import { Component, Input } from '@angular/core';
import { NewsItem } from '../../../core/models/news.model';

@Component({
  selector: 'app-news-item-card',
  templateUrl: './news-item-card.component.html',
  styleUrls: ['./news-item-card.component.scss'],
})
export class NewsItemCardComponent {
  @Input({ required: true }) item!: NewsItem;

  trackBySymbol = (_: number, s: string) => s;
}
