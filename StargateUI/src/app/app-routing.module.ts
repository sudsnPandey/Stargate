import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PersonlistComponent } from './personlist/personlist.component';
import { AddpersonComponent } from './addperson/addperson.component';
import { PersondetailComponent } from './persondetail/persondetail.component';

const routes: Routes = [
  { path: "", component: PersonlistComponent },
  { path: "person/new", component: AddpersonComponent },
  { path: "person/:name", component: PersondetailComponent}
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
