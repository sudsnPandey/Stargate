import { Component, OnInit } from '@angular/core';
import { Router, ActivatedRoute } from '@angular/router';
import { Person } from '../models/models';
import { StargateApiService } from '../stargate-api.service';

@Component({
  selector: 'app-updateperson',
  standalone: false,
  templateUrl: './updateperson.component.html',
  styleUrl: './updateperson.component.css'
})
export class UpdatepersonComponent implements OnInit{
  readonly minDate = new Date();
  person: Person = {} as Person;
  name: string = "";

  loading: boolean = false;
  constructor(private router: Router, private route: ActivatedRoute, private stargateApiService: StargateApiService) { }

  ngOnInit(): void {
    this.route.params.subscribe(params => {
      this.name = decodeURIComponent(params['name']);
      this.getPersonDetail();
    })
  }

  goBack(): void {
    this.router.navigate([`/persons/${encodeURIComponent(this.name)}`]);
  }

  getPersonDetail(): void {
    this.stargateApiService.getSinglePerson(this.name).subscribe({
      next: (response) => {
        this.person = response.person;
      },
      error: (err) => {
        console.error("error in retrieving person detail", err);
        this.person = {} as Person;
      }
    });
  }

  onSubmit(): void {
      this.stargateApiService.createUpdateDuty(this.person).subscribe({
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
}
