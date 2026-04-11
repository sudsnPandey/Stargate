import { Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-personlist',
  standalone: false,
  templateUrl: './personlist.component.html',
  styleUrl: './personlist.component.css'
})
export class PersonlistComponent {
  constructor(private router: Router) {
  }
  addNewPerson(): void {
    this.router.navigate(['/person/new']);
  }
}
