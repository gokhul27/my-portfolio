import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth-guard';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./features/home/home').then((m) => m.Home),
  },
  {
    path: 'about',
    loadComponent: () => import('./features/about/about').then((m) => m.About),
  },
  {
    path: 'projects',
    loadComponent: () =>
      import('./features/projects/project-list/project-list').then((m) => m.ProjectList),
  },
  {
    path: 'skills',
    loadComponent: () =>
      import('./features/skills/skills-list/skills-list').then((m) => m.SkillsList),
  },
  {
    path: 'experience',
    loadComponent: () =>
      import('./features/experience/experience-list/experience-list').then(
        (m) => m.ExperienceList,
      ),
  },
  {
    path: 'contact',
    loadComponent: () =>
      import('./features/contact/contact-form/contact-form').then((m) => m.ContactForm),
  },
  {
    path: 'admin/login',
    loadComponent: () => import('./features/admin/login/login').then((m) => m.Login),
  },
  {
    path: 'admin/dashboard',
    loadComponent: () => import('./features/admin/dashboard/dashboard').then((m) => m.Dashboard),
    canActivate: [authGuard],
  },
  {
    path: '**',
    loadComponent: () => import('./features/not-found/not-found').then((m) => m.NotFound),
  },
];
