import type { ApplicationDetail, ApplicationSummary, DashboardStats } from '../types';
import api from './apiClient';

export async function getApplications(): Promise<ApplicationSummary[]> {
  const response = await api.get<ApplicationSummary[]>('/api/applications');
  return response.data;
}

export async function getApplicationById(id: string): Promise<ApplicationDetail> {
  const response = await api.get<ApplicationDetail>(`/api/applications/${id}`);
  return response.data;
}

export async function updateApplicationStatus(id: string, status: string): Promise<void> {
  await api.patch(`/api/applications/${id}/status`, { status });
}

export async function deleteApplication(id: string): Promise<void> {
  await api.delete(`/api/applications/${id}`);
}

export async function getDashboardStats(): Promise<DashboardStats> {
  const response = await api.get<DashboardStats>('/api/applications/dashboard');
  return response.data;
}
