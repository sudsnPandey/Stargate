import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PersonlistComponent } from './personlist/personlist.component';
import { AddpersonComponent } from './addperson/addperson.component';

const routes: Routes = [
  { path: "", component: PersonlistComponent },
  { path: "person/new", component: AddpersonComponent}
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
