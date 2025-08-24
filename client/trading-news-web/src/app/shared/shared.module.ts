import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { NewsItemCardComponent } from './components/news-item-card/news-item-card.component';
import { NewsListComponent } from './components/news-list/news-list.component';
import { SearchBarComponent } from './components/search-bar/search-bar.component';
import { SvgDataUriPipe } from './pipes/svg-data-uri.pipe';

@NgModule({
  declarations: [
    NewsItemCardComponent,
    NewsListComponent,
    SearchBarComponent,
    SvgDataUriPipe 
  ],
  imports: [
    CommonModule,   
    FormsModule      
  ],
  exports: [
    NewsItemCardComponent,
    NewsListComponent,
    SearchBarComponent,
    SvgDataUriPipe
  ]
})
export class SharedModule {}
