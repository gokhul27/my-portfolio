export interface Project {
  id: number;
  title: string;
  slug: string;
  shortDescription: string;
  description: string;
  imageUrl: string | null;
  repositoryUrl: string | null;
  liveUrl: string | null;
  displayOrder: number;
  isFeatured: boolean;
  technologies: string[];
}

export interface CreateProjectRequest {
  title: string;
  slug: string;
  shortDescription: string;
  description: string;
  imageUrl: string | null;
  repositoryUrl: string | null;
  liveUrl: string | null;
  displayOrder: number;
  isFeatured: boolean;
  technologies: string[];
}

export type UpdateProjectRequest = CreateProjectRequest & { id: number };
