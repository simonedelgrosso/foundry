export const workItemTypes = ['Task', 'Bug'] as const;
export const workItemStatuses = ['Open', 'InProgress', 'Done'] as const;
export const workItemPriorities = ['High', 'Medium', 'Low'] as const;

export type WorkItemType = (typeof workItemTypes)[number];
export type WorkItemStatus = (typeof workItemStatuses)[number];
export type WorkItemPriority = (typeof workItemPriorities)[number];

export const workItemStatusLabels: Record<WorkItemStatus, string> = {
  Open: 'Open',
  InProgress: 'In progress',
  Done: 'Done',
};

export interface WorkItemDetails {
  type: WorkItemType;
  title: string;
  description: string | null;
  completionCriteria: string | null;
  priority: WorkItemPriority;
}

export interface UpdateWorkItem extends WorkItemDetails {
  status: WorkItemStatus;
}

export interface WorkItemDto extends UpdateWorkItem {
  id: number;
  projectId: number;
}
