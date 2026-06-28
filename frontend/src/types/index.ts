export type ApplicationStatus = 'Draft' | 'Applied' | 'Interview' | 'Rejected' | 'Offer';

export const APPLICATION_STATUSES: ApplicationStatus[] = [
  'Draft',
  'Applied',
  'Interview',
  'Rejected',
  'Offer',
];

export interface ApplicationSummary {
  id: string;
  companyName: string;
  roleName: string;
  status: ApplicationStatus;
  createdAt: string;
}

export interface ApplicationDetail extends ApplicationSummary {
  recruiterEmail: string;
  jobDescription: string;
  skills: string[];
  emailSubject: string;
  emailBody: string;
  linkedInMessage: string;
  aiProviderUsed: string;
}

export interface DashboardStats {
  totalApplications: number;
  draft: number;
  applied: number;
  interview: number;
  rejected: number;
  offer: number;
}

export interface GenerateResult {
  jobId: number;
  companyName: string;
  roleName: string;
  skills: string[];
  emailSubject: string;
  emailBody: string;
  linkedInMessage: string;
}

export interface LoginResponse {
  token: string;
  expiresAt: string;
  username: string;
}

export type ToastType = 'success' | 'error' | 'info';

export interface ToastMessage {
  id: string;
  type: ToastType;
  message: string;
}
