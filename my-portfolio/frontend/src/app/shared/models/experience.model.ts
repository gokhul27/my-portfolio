export interface Experience {
  id: number;
  companyName: string;
  role: string;
  location: string | null;
  startDate: string;
  endDate: string | null;
  description: string;
  displayOrder: number;
  isCurrent: boolean;
}

export type CreateExperienceRequest = Omit<Experience, 'id' | 'isCurrent'>;

export type UpdateExperienceRequest = Omit<Experience, 'isCurrent'>;
