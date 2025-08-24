import { Component, EventEmitter, Output } from '@angular/core';

@Component({
  selector: 'app-search-bar',
  templateUrl: './search-bar.component.html',
  styleUrls: ['./search-bar.component.css']
})
export class SearchBarComponent {
  query = '';
  instrument = 'AAPL';

  @Output() search = new EventEmitter<string>();
  @Output() byInstrument = new EventEmitter<string>();

  emitSearch() {
    const t = this.query?.trim();
    if (t) this.search.emit(t);
  }
  emitByInstrument() {
    const name = (this.instrument || '').trim();
    if (name) this.byInstrument.emit(name);
  }
}
