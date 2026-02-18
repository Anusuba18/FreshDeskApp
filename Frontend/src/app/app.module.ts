import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { CrudFreshDeskComponent } from './crud-fresh-desk/crud-fresh-desk.component';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { StripHtmlPipe } from './strip-html.pipe';

@NgModule({
  declarations: [
    AppComponent,
    CrudFreshDeskComponent,
    StripHtmlPipe
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,HttpClientModule,FormsModule
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }
