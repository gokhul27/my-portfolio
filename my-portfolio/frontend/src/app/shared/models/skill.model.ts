export enum SkillCategory {
  Frontend = 1,
  Backend = 2,
  Database = 3,
  DevOps = 4,
  Tools = 5,
  Other = 6,
}

export interface Skill {
  id: number;
  name: string;
  category: SkillCategory;
  proficiencyLevel: number;
  iconUrl: string | null;
  displayOrder: number;
}

export type CreateSkillRequest = Omit<Skill, 'id'>;

export type UpdateSkillRequest = Skill;
