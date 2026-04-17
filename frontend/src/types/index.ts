export interface WorkflowDefinition {
  id: string;
  name: string;
  slug: string;
  description: string;
  status: 'Draft' | 'Published' | 'Archived';
  version: number;
  stepsJson: string | null;
  startStepId: string | null;
  createdAt: string;
  updatedAt: string;
}

export interface WorkflowStep {
  stepId: string;
  type: 'Start' | 'End' | 'HumanTask' | 'AutoTask';
  name: string;
  description?: string;
  nextSteps: string[];
  assignedRole?: string;
  metadata?: Record<string, unknown>;
}

export interface WorkflowStepsGraph {
  nodes: WorkflowStep[];
  edges: { from: string; to: string }[];
}

export interface WorkflowInstance {
  id: string;
  workflowDefinitionId: string;
  workflowName: string;
  status: 'Running' | 'Completed' | 'Failed' | 'Suspended' | 'Cancelled';
  currentStepId: string | null;
  startedAt: string;
  completedAt: string | null;
  taskCount: number;
}

export interface WorkflowTask {
  id: string;
  workflowInstanceId: string;
  stepId: string;
  taskType: string;
  name: string;
  description: string | null;
  status: 'Pending' | 'InProgress' | 'Completed' | 'Skipped';
  assignedToUserId: string | null;
  completedAt: string | null;
  result: string | null;
  dueAt: string | null;
  createdAt: string;
}
