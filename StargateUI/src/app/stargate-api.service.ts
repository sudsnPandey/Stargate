import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { CreatePersonResponse, GetAllPersonsResponse } from './models/models';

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
  createPerson(name: string): Observable<CreatePersonResponse> {
    return this.httpClient.post<CreatePersonResponse>(`${this.apiUrl}/Person`, JSON.stringify(name), {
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
}
