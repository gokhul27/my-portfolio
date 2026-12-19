import { Component, inject, signal } from '@angular/core';
import { Projects } from '../projects';
import { Project } from '../../../shared/models/project.model';

@Component({
  imports: [],
  selector: 'app-project-list',
  styleUrl: './project-list.scss',
  templateUrl: './project-list.html',
})
export class ProjectList {
  private readonly projectsService = inject(Projects);

  protected readonly projects = signal<Project[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal<string | null>(null);

  constructor() {
    this.projectsService.getAll().subscribe({
      next: (projects) => {
        this.projects.set(projects);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Unable to load projects right now. Please try again later.');
        this.isLoading.set(false);
      },
    });
  }
}
