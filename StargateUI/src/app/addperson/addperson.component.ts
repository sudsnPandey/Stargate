import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { StargateApiService } from '../stargate-api.service';
import { Person } from '../models/models';

@Component({
  selector: 'app-addperson',
  standalone: false,
  templateUrl: './addperson.component.html',
  styleUrl: './addperson.component.css'
})
export class AddpersonComponent {
  readonly minDate = new Date();
  person: Person = {} as Person;
  
  loading: boolean = false;
  constructor(private router: Router, private stargateApiService: StargateApiService) { }

  goBack(): void {
    this.router.navigate(['/']);
  }

  onSubmit(): void {
    this.stargateApiService.createPerson(this.person).subscribe({
      next: (response) => {
        if (response.success) {
          // lets create a duty if exists
          console.log(this.person.currentRank, this.person.currentDutyTitle);
          if (this.person.currentRank || this.person.currentDutyTitle) {
            this.stargateApiService.createDuty(this.person).subscribe({
              next: (response2) => {
                if (response2.success) {
                  this.router.navigate(['/']);
                }
                else {
                  console.error(`Error creating duty for ${this.person.name}`, response2.message);
                }
              },
              error: (error) => {
                console.error(`Error creating duty for ${this.person.name}`);
              }
            });
          }
          else {
            this.router.navigate(['/']);
          }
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
