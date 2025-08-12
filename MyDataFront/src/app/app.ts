import { provideHttpClient } from '@angular/common/http';
import { Component, signal } from '@angular/core';

import { YouthOutcomesService } from '../services/youth-outcomes.service';
import { Organization } from '../types/organization.model';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  standalone: false,
  styleUrl: './app.css',
})
export class App {
  protected readonly title = signal('MyDataFront');
  orgs: Organization[] = [];

  constructor(private youthOutcomesService: YouthOutcomesService) {
    this.youthOutcomesService.getOrgs().subscribe({
      next: (data) => {
        this.orgs = data;
      },
      error: (err) => {
        console.error('Error fetching organizations:', err);
      }
    });
  }
}
