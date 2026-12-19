import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Projects } from '../../projects/projects';
import { Skills } from '../../skills/skills';
import { Experience as ExperienceService } from '../../experience/experience';
import { Contact } from '../../contact/contact';
import { Project } from '../../../shared/models/project.model';
import { Skill, SkillCategory } from '../../../shared/models/skill.model';
import { Experience } from '../../../shared/models/experience.model';
import { ContactMessage } from '../../../shared/models/contact-message.model';

type DashboardTab = 'projects' | 'skills' | 'experience' | 'messages';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-dashboard',
  styleUrl: './dashboard.scss',
  templateUrl: './dashboard.html',
})
export class Dashboard {
  private readonly projectsService = inject(Projects);
  private readonly skillsService = inject(Skills);
  private readonly experienceService = inject(ExperienceService);
  private readonly contactService = inject(Contact);
  private readonly formBuilder = inject(FormBuilder);

  protected readonly activeTab = signal<DashboardTab>('projects');
  protected readonly tabs: DashboardTab[] = ['projects', 'skills', 'experience', 'messages'];
  protected readonly skillCategories = [
    { value: SkillCategory.Frontend, label: 'Frontend' },
    { value: SkillCategory.Backend, label: 'Backend' },
    { value: SkillCategory.Database, label: 'Database' },
    { value: SkillCategory.DevOps, label: 'DevOps' },
    { value: SkillCategory.Tools, label: 'Tools' },
    { value: SkillCategory.Other, label: 'Other' },
  ];

  protected readonly projects = signal<Project[]>([]);
  protected readonly editingProjectId = signal<number | null>(null);
  protected readonly projectForm = this.formBuilder.nonNullable.group({
    title: ['', Validators.required],
    slug: ['', Validators.required],
    shortDescription: ['', Validators.required],
    description: ['', Validators.required],
    imageUrl: [''],
    repositoryUrl: [''],
    liveUrl: [''],
    displayOrder: [0, Validators.required],
    isFeatured: [false],
    technologiesText: [''],
  });

  protected readonly skills = signal<Skill[]>([]);
  protected readonly editingSkillId = signal<number | null>(null);
  protected readonly skillForm = this.formBuilder.nonNullable.group({
    name: ['', Validators.required],
    category: [SkillCategory.Frontend, Validators.required],
    proficiencyLevel: [3, [Validators.required, Validators.min(1), Validators.max(5)]],
    iconUrl: [''],
    displayOrder: [0, Validators.required],
  });

  protected readonly experiences = signal<Experience[]>([]);
  protected readonly editingExperienceId = signal<number | null>(null);
  protected readonly experienceForm = this.formBuilder.nonNullable.group({
    companyName: ['', Validators.required],
    role: ['', Validators.required],
    location: [''],
    startDate: ['', Validators.required],
    endDate: [''],
    description: ['', Validators.required],
    displayOrder: [0, Validators.required],
  });

  protected readonly messages = signal<ContactMessage[]>([]);

  constructor() {
    this.loadProjects();
    this.loadSkills();
    this.loadExperiences();
    this.loadMessages();
  }

  setTab(tab: DashboardTab): void {
    this.activeTab.set(tab);
  }

  private loadProjects(): void {
    this.projectsService.getAll().subscribe((projects) => this.projects.set(projects));
  }

  private loadSkills(): void {
    this.skillsService.getAll().subscribe((skills) => this.skills.set(skills));
  }

  private loadExperiences(): void {
    this.experienceService.getAll().subscribe((experiences) => this.experiences.set(experiences));
  }

  private loadMessages(): void {
    this.contactService.getAll().subscribe((messages) => this.messages.set(messages));
  }

  editProject(project: Project): void {
    this.editingProjectId.set(project.id);
    this.projectForm.setValue({
      title: project.title,
      slug: project.slug,
      shortDescription: project.shortDescription,
      description: project.description,
      imageUrl: project.imageUrl ?? '',
      repositoryUrl: project.repositoryUrl ?? '',
      liveUrl: project.liveUrl ?? '',
      displayOrder: project.displayOrder,
      isFeatured: project.isFeatured,
      technologiesText: project.technologies.join(', '),
    });
  }

  resetProjectForm(): void {
    this.editingProjectId.set(null);
    this.projectForm.reset({
      title: '',
      slug: '',
      shortDescription: '',
      description: '',
      imageUrl: '',
      repositoryUrl: '',
      liveUrl: '',
      displayOrder: 0,
      isFeatured: false,
      technologiesText: '',
    });
  }

  submitProject(): void {
    if (this.projectForm.invalid) {
      this.projectForm.markAllAsTouched();
      return;
    }

    const value = this.projectForm.getRawValue();
    const technologies = value.technologiesText
      .split(',')
      .map((tech) => tech.trim())
      .filter((tech) => tech.length > 0);

    const payload = {
      title: value.title,
      slug: value.slug,
      shortDescription: value.shortDescription,
      description: value.description,
      imageUrl: value.imageUrl || null,
      repositoryUrl: value.repositoryUrl || null,
      liveUrl: value.liveUrl || null,
      displayOrder: value.displayOrder,
      isFeatured: value.isFeatured,
      technologies,
    };

    const editingId = this.editingProjectId();
    const onSaved = () => {
      this.resetProjectForm();
      this.loadProjects();
    };

    if (editingId) {
      this.projectsService.update({ ...payload, id: editingId }).subscribe(onSaved);
    } else {
      this.projectsService.create(payload).subscribe(onSaved);
    }
  }

  deleteProject(project: Project): void {
    if (!confirm(`Delete project "${project.title}"?`)) {
      return;
    }
    this.projectsService.delete(project.id).subscribe(() => this.loadProjects());
  }

  editSkill(skill: Skill): void {
    this.editingSkillId.set(skill.id);
    this.skillForm.setValue({
      name: skill.name,
      category: skill.category,
      proficiencyLevel: skill.proficiencyLevel,
      iconUrl: skill.iconUrl ?? '',
      displayOrder: skill.displayOrder,
    });
  }

  resetSkillForm(): void {
    this.editingSkillId.set(null);
    this.skillForm.reset({
      name: '',
      category: SkillCategory.Frontend,
      proficiencyLevel: 3,
      iconUrl: '',
      displayOrder: 0,
    });
  }

  submitSkill(): void {
    if (this.skillForm.invalid) {
      this.skillForm.markAllAsTouched();
      return;
    }

    const value = this.skillForm.getRawValue();
    const payload = {
      name: value.name,
      category: value.category,
      proficiencyLevel: value.proficiencyLevel,
      iconUrl: value.iconUrl || null,
      displayOrder: value.displayOrder,
    };

    const editingId = this.editingSkillId();
    const onSaved = () => {
      this.resetSkillForm();
      this.loadSkills();
    };

    if (editingId) {
      this.skillsService.update({ ...payload, id: editingId }).subscribe(onSaved);
    } else {
      this.skillsService.create(payload).subscribe(onSaved);
    }
  }

  deleteSkill(skill: Skill): void {
    if (!confirm(`Delete skill "${skill.name}"?`)) {
      return;
    }
    this.skillsService.delete(skill.id).subscribe(() => this.loadSkills());
  }

  editExperience(experience: Experience): void {
    this.editingExperienceId.set(experience.id);
    this.experienceForm.setValue({
      companyName: experience.companyName,
      role: experience.role,
      location: experience.location ?? '',
      startDate: experience.startDate.substring(0, 10),
      endDate: experience.endDate ? experience.endDate.substring(0, 10) : '',
      description: experience.description,
      displayOrder: experience.displayOrder,
    });
  }

  resetExperienceForm(): void {
    this.editingExperienceId.set(null);
    this.experienceForm.reset({
      companyName: '',
      role: '',
      location: '',
      startDate: '',
      endDate: '',
      description: '',
      displayOrder: 0,
    });
  }

  submitExperience(): void {
    if (this.experienceForm.invalid) {
      this.experienceForm.markAllAsTouched();
      return;
    }

    const value = this.experienceForm.getRawValue();
    const payload = {
      companyName: value.companyName,
      role: value.role,
      location: value.location || null,
      startDate: value.startDate,
      endDate: value.endDate || null,
      description: value.description,
      displayOrder: value.displayOrder,
    };

    const editingId = this.editingExperienceId();
    const onSaved = () => {
      this.resetExperienceForm();
      this.loadExperiences();
    };

    if (editingId) {
      this.experienceService.update({ ...payload, id: editingId }).subscribe(onSaved);
    } else {
      this.experienceService.create(payload).subscribe(onSaved);
    }
  }

  deleteExperience(experience: Experience): void {
    if (!confirm(`Delete experience at "${experience.companyName}"?`)) {
      return;
    }
    this.experienceService.delete(experience.id).subscribe(() => this.loadExperiences());
  }
}
