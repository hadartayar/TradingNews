import { Inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { catchError, Observable, of, retry, shareReplay, switchMap, timer } from 'rxjs';
import { API_BASE_URL } from '../tokens';
import { NewsItem } from '../models/news.model';

@Injectable({ providedIn: 'root' })
export class NewsService {
  constructor(private http: HttpClient, @Inject(API_BASE_URL) private baseUrl: string) {}

   getLatest(): Observable<NewsItem[]> {
    return this.http.get<NewsItem[]>(`${this.baseUrl}/api/public/latest`).pipe(
      retry({ count: 2, delay: 300 }),
      catchError(err => {
        console.error('getLatest failed', err);
        return of([] as NewsItem[]);
      }),
      shareReplay({ bufferSize: 1, refCount: true })
    );
  }

  getAll(): Observable<NewsItem[]> {
    return this.http.get<NewsItem[]>(`${this.baseUrl}/api/news`).pipe(
      retry({ count: 2, delay: 300 }),
      catchError(err => {
        console.error('getAll failed', err);
        return of([] as NewsItem[]);
      }),
      shareReplay({ bufferSize: 1, refCount: true })
    );
  }

  getLatestLive(periodMs = 60_000): Observable<NewsItem[]> {
    return timer(0, periodMs).pipe(
      switchMap(() => this.getLatest())
    );
  }

   search(text: string): Observable<NewsItem[]> {
    const params = new HttpParams().set('text', text.trim());
    return this.http.get<NewsItem[]>(`${this.baseUrl}/api/news/search`, { params });
  }
  
  byInstrument(name: string, limit = 10): Observable<NewsItem[]> {
    const params = new HttpParams().set('limit', limit);
    return this.http.get<NewsItem[]>(
      `${this.baseUrl}/api/news/by-instrument/${encodeURIComponent(name.trim())}`, { params }
    );
  }
}
