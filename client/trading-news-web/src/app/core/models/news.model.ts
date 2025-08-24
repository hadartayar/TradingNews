export interface NewsItem {
  id: number;
  providerId: string;
  title: string;
  summary?: string | null;
  url: string;
  publishedAt: string;         
  source: string;
  imageUrl?: string | null;
  instrumentSymbols?: string | null; 
  sparklineSvg?: string | null;       
}
