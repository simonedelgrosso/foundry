export const projectCategories = ['Other', 'Web', 'Mobile', 'Desktop', 'Game', 'Embedded'] as const;
export const projectStatusFilters = ['All', 'Active', 'Archived'] as const;

export type ProjectCategory = (typeof projectCategories)[number];
export type ProjectStatusFilter = (typeof projectStatusFilters)[number];

export interface CreateProjectRequest {
  name: string;
  description: string;
  category: ProjectCategory;
}

export interface ProjectDto extends CreateProjectRequest {
  id: number;
  isArchived: boolean;
}
