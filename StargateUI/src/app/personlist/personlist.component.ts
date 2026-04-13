import { AfterViewInit, Component, OnInit, ViewChild } from '@angular/core';
import { Router } from '@angular/router';
import { Person } from '../models/models';
import { StargateApiService } from '../stargate-api.service';
import { MatPaginator } from '@angular/material/paginator';
import { MatTableDataSource } from '@angular/material/table';

@Component({
  selector: 'app-personlist',
  standalone: false,
  templateUrl: './personlist.component.html',
  styleUrl: './personlist.component.css'
})
export class PersonlistComponent implements OnInit, AfterViewInit{
  datasource = new MatTableDataSource<Person>([]);
  @ViewChild(MatPaginator) paginator!: MatPaginator;

  columns = [
    {
      columnDef: 'id',
      header: 'Id',
      cell: (element: Person) => `${element.personId}`,
    },
    {
      columnDef: 'name',
      header: 'Name',
      cell: (element: Person) => `${element.name}`,
    },
    {
      columnDef: 'rank',
      header: 'Rank',
      cell: (element: Person) => `${element.currentRank || '-'}`,
    },
    {
      columnDef: 'duty',
      header: 'Duty',
      cell: (element: Person) => `${element.currentDutyTitle || '-'}`,
    },
    {
      columnDef: 'actions',
      header: '',
      cell: (element: Person) => ''
    }
  ];
  displayedColumns = this.columns.map(c => c.columnDef);

  constructor(private router: Router, private stargateApiService: StargateApiService) {
  }

  ngOnInit(): void {
    this.getAllPersons();
  }
  ngAfterViewInit(): void {
    setTimeout(() => {
      this.datasource.paginator = this.paginator;
    },500);
  }

  addNewPerson(): void {
    this.router.navigate(['/persons/new']);
  }
  getAllPersons(): void {
    this.stargateApiService.getAllPeople().subscribe({
      next: (response) => {
        if (response.success) {
          this.datasource.data = response.people;
        } else {
          console.error(response.message);
        }
      },
      error: (err) => {
        console.error('Error fetching persons:', err);
      }
    });
  }

  viewPerson(name: string): void {
    this.router.navigate(['/persons', encodeURIComponent(name)]);
  }
}
