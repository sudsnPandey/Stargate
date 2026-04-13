import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Person } from '../models/models';
import { StargateApiService } from '../stargate-api.service';

@Component({
  selector: 'app-persondetail',
  standalone: false,
  templateUrl: './persondetail.component.html',
  styleUrl: './persondetail.component.css'
})
export class PersondetailComponent implements OnInit{
  name: string = '';
  detail: Person | null = null;
  constructor(private router: Router, private route: ActivatedRoute, private apiService: StargateApiService) { }

  ngOnInit() {
    this.route.params.subscribe(params => {
      this.name = decodeURIComponent(params['name']);
      this.getPersonDetail();
    })
  }

  goBack(): void {
    this.router.navigate(['/']);
  }

  getPersonDetail(): void {
    this.apiService.getSinglePerson(this.name).subscribe({
      next: (response) => {
        this.detail = response.person;
      },
      error: (err) => {
        console.error("error in retrieving person detail", err);
      }
    });
  }

  formatDate(date: Date | string | null): string {
    if (!date) return 'Not defined';
    return new Date(date).toLocaleDateString();
  }

  canUpdate(): boolean {
    return !this.detail?.currentRank && !this.detail?.currentDutyTitle;
  }

  update(): void {
    this.router.navigate([`/persons/${encodeURIComponent(this.name)}/edit`]);
  }
}
