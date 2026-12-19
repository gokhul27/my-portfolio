import { Component, computed, inject, signal } from '@angular/core';
import { Skills } from '../skills';
import { Skill, SkillCategory } from '../../../shared/models/skill.model';

interface SkillGroup {
  category: string;
  skills: Skill[];
}

const CATEGORY_LABELS: Record<SkillCategory, string> = {
  [SkillCategory.Frontend]: 'Frontend',
  [SkillCategory.Backend]: 'Backend',
  [SkillCategory.Database]: 'Database',
  [SkillCategory.DevOps]: 'DevOps',
  [SkillCategory.Tools]: 'Tools',
  [SkillCategory.Other]: 'Other',
};

@Component({
  imports: [],
  selector: 'app-skills',
  styleUrl: './skills-list.scss',
  templateUrl: './skills-list.html',
})
export class SkillsList {
  private readonly skillsService = inject(Skills);

  protected readonly skills = signal<Skill[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal<string | null>(null);

  protected readonly groups = computed<SkillGroup[]>(() => {
    const grouped = new Map<SkillCategory, Skill[]>();
    for (const skill of this.skills()) {
      const list = grouped.get(skill.category) ?? [];
      list.push(skill);
      grouped.set(skill.category, list);
    }
    return [...grouped.entries()]
      .sort(([a], [b]) => a - b)
      .map(([category, skills]) => ({
        category: CATEGORY_LABELS[category],
        skills: skills.sort((a, b) => a.displayOrder - b.displayOrder),
      }));
  });

  constructor() {
    this.skillsService.getAll().subscribe({
      next: (skills) => {
        this.skills.set(skills);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Unable to load skills right now. Please try again later.');
        this.isLoading.set(false);
      },
    });
  }
}
