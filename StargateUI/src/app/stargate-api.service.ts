import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { CreateDutyResponse, CreatePersonResponse, GetAllPersonsResponse, Person, PersonResponse } from './models/models';

@Injectable({
  providedIn: 'root'
})
export class StargateApiService {
  apiUrl = '';
  constructor(private httpClient: HttpClient) { }

  // handle Error as generic
  handleError<T>(result: T, operation = 'operation') {
    return (error: any): Observable<T> => {
      console.error(`${operation} failed: ${error.message}`);
      return of(result);
    }
  }

  // Create a new person
  createPerson(person: Person): Observable<CreatePersonResponse> {
    return this.httpClient.post<CreatePersonResponse>(`${this.apiUrl}/Person`, JSON.stringify(person.name), {
      headers: { 'Content-Type': 'application/json' }
    }).pipe(
      catchError(this.handleError<CreatePersonResponse>({
        success: false,
        message: 'Backend server is not running. Please start the API server.',
        responseCode: 503,
        id: 0
      }, 'createPerson'))
    );
  }

  // Create a new duty
  createUpdateDuty(person: Person): Observable<CreateDutyResponse> {
    return this.httpClient.post<CreateDutyResponse>(`${this.apiUrl}/AstronautDuty`, this.toDutyRequest(person), {
      headers: { 'Content-Type': 'application/json' }
    }).pipe(
      catchError(this.handleError<CreateDutyResponse>({
        success: false,
        message: 'Backend server is not running. Please start the API server.',
        responseCode: 503,
        id: 0
      }, 'CreateDuty'))
    );
  }

  // Get all people
  getAllPeople(): Observable<GetAllPersonsResponse> {
    return this.httpClient.get<GetAllPersonsResponse>(`${this.apiUrl}/Person`)
      .pipe(
        catchError(this.handleError<GetAllPersonsResponse>({
          success: false,
          message: 'Backend server is not running. Please start the API server.',
          responseCode: 503,
          people: []
        } as GetAllPersonsResponse, 'getAllPeople'))
    );
  }

  // Get a single person
  getSinglePerson(name: string): Observable<PersonResponse> {
    return this.httpClient.get<PersonResponse>(`${this.apiUrl}/Person/${name}`)
      .pipe(
        catchError(this.handleError<PersonResponse>({
          success: false,
          message: 'Backend server is not running. Please start the API server.',
          responseCode: 503,
          person: {} as Person
        }, 'getSinglePerson'))
    )
  };

  // Mappers
  toDutyRequest(person: Person): string {
    return JSON.stringify({
      name: person.name,
      rank: person.currentRank,
      dutyTitle: person.currentDutyTitle,
      dutyStartDate: person.careerStartDate
    });
  };
}
