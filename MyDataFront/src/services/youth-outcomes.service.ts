import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Organization } from '../types/organization.model';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class YouthOutcomesService {
  constructor(private http: HttpClient) { }

  getOrgs(): Observable<Organization[]> {
    return this.http.get<Organization[]>('/api/YouthOutcomes');
  }

}
