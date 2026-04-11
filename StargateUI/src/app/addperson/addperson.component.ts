import { Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-addperson',
  standalone: false,
  templateUrl: './addperson.component.html',
  styleUrl: './addperson.component.css'
})
export class AddpersonComponent {
  name: string = "";
  loading: boolean = false;
  constructor(private router: Router) { }

  goBack(): void {
    this.router.navigate(['/']);
  }

  onSubmit(): void {

  }
}
