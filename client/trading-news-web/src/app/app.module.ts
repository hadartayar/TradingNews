import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';

import { AppComponent } from './app.component';
import { SharedModule } from './shared/shared.module';

// אופציונלי: Token + Interceptor לפיתוח
import { API_BASE_URL } from './core/tokens';
import { AuthInterceptor } from './core/interceptors/auth.interceptor';

@NgModule({
  declarations: [AppComponent],    
  imports: [
    BrowserModule,
    HttpClientModule,
    SharedModule              
  ],
  providers: [
    { provide: API_BASE_URL, useValue: 'http://localhost:5143' },
    { provide: HTTP_INTERCEPTORS, useClass: AuthInterceptor, multi: true },
  ],
  bootstrap: [AppComponent]
})
export class AppModule {}
