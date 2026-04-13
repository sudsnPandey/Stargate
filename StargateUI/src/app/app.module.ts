import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { FormsModule } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';
import { provideNativeDateAdapter } from '@angular/material/core';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { HeaderComponent } from './header/header.component';
import { PersonlistComponent } from './personlist/personlist.component';
import { MaterialModule } from './material.module';
import { AddpersonComponent } from './addperson/addperson.component';
import { MatPaginatorModule } from '@angular/material/paginator';
import { PersondetailComponent } from './persondetail/persondetail.component';
import { UpdatepersonComponent } from './updateperson/updateperson.component';

@NgModule({
  declarations: [
    AppComponent,
    HeaderComponent,
    PersonlistComponent,
    AddpersonComponent,
    PersondetailComponent,
    UpdatepersonComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    MaterialModule,
    FormsModule,
    HttpClientModule,
    MatPaginatorModule,
  ],
  providers: [provideNativeDateAdapter()],
  bootstrap: [AppComponent]
})
export class AppModule { }
