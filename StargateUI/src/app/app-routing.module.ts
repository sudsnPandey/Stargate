import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PersonlistComponent } from './personlist/personlist.component';
import { AddpersonComponent } from './addperson/addperson.component';
import { PersondetailComponent } from './persondetail/persondetail.component';
import { UpdatepersonComponent } from './updateperson/updateperson.component';

const routes: Routes = [
  { path: "", component: PersonlistComponent },
  { path: "persons/new", component: AddpersonComponent },
  { path: "persons/:name/edit", component: UpdatepersonComponent},
  { path: "persons/:name", component: PersondetailComponent },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
