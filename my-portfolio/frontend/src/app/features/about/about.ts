import { Component } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-about',
  styleUrl: './about.scss',
  templateUrl: './about.html',
})
export class About {
  protected readonly highlights = [
    {
      title: 'Clean Architecture',
      description: 'Backends built around SOLID principles, CQRS, and clear layer boundaries.',
    },
    {
      title: 'Modern Angular',
      description: 'Standalone components, signals, and performant, accessible interfaces.',
    },
    {
      title: 'End-to-End Ownership',
      description: 'Comfortable across the stack: database design, APIs, DevOps, and UI.',
    },
  ];
}
