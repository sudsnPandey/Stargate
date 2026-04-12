import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { StargateApiService } from '../stargate-api.service';

@Component({
  selector: 'app-addperson',
  standalone: false,
  templateUrl: './addperson.component.html',
  styleUrl: './addperson.component.css'
})
export class AddpersonComponent {
  name: string = "";
  loading: boolean = false;
  constructor(private router: Router, private stargateApiService: StargateApiService) { }

  goBack(): void {
    this.router.navigate(['/']);
  }

  onSubmit(): void {
    this.stargateApiService.createPerson(this.name).subscribe({
      next: (response) => {
        if (response.success) {
          this.router.navigate(['/']);
        } else {
          console.error(response.message);
        }
      },
      error: (error) => {
        console.error('Error creating person:', error);
      }
    });
  }
}
