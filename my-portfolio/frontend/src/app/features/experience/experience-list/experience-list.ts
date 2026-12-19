import { Component, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { Experience as ExperienceService } from '../experience';
import { Experience } from '../../../shared/models/experience.model';

@Component({
  imports: [DatePipe],
  selector: 'app-experience',
  styleUrl: './experience-list.scss',
  templateUrl: './experience-list.html',
})
export class ExperienceList {
  private readonly experienceService = inject(ExperienceService);

  protected readonly experiences = signal<Experience[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal<string | null>(null);

  constructor() {
    this.experienceService.getAll().subscribe({
      next: (experiences) => {
        this.experiences.set(experiences);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Unable to load experience right now. Please try again later.');
        this.isLoading.set(false);
      },
    });
  }
}
