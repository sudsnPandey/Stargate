import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { FormsModule } from '@angular/forms';


import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { HeaderComponent } from './header/header.component';
import { PersonlistComponent } from './personlist/personlist.component';
import { MaterialModule } from './material.module';
import { AddpersonComponent } from './addperson/addperson.component';

@NgModule({
  declarations: [
    AppComponent,
    HeaderComponent,
    PersonlistComponent,
    AddpersonComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    MaterialModule,
    FormsModule
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }
