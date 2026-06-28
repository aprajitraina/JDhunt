import type { GenerateResult } from '../types';
import api from './apiClient';

export async function generateApplication(
  recruiterEmail: string,
  jobDescription: string,
): Promise<GenerateResult> {
  const response = await api.post<GenerateResult>('/api/jobs/generate', {
    recruiterEmail,
    jobDescription,
  });
  return response.data;
}
