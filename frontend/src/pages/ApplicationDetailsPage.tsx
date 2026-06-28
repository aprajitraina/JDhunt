import { motion } from 'framer-motion';
import { ArrowLeft, Building2, Copy, Mail, User, XCircle } from 'lucide-react';
import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import EmptyState from '../components/EmptyState';
import LoadingSpinner from '../components/LoadingSpinner';
import StatusBadge from '../components/StatusBadge';
import { useToast } from '../contexts/ToastContext';
import { APPLICATION_STATUSES, type ApplicationDetail } from '../types';
import { getApplicationById, updateApplicationStatus } from '../services/applicationService';

export default function ApplicationDetailsPage() {
  const { id } = useParams<{ id: string }>();
  const { showToast } = useToast();
  const [application, setApplication] = useState<ApplicationDetail | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [statusUpdating, setStatusUpdating] = useState(false);

  useEffect(() => {
    const load = async () => {
      if (!id) return;
      setLoading(true);
      setError('');
      try {
        const data = await getApplicationById(id);
        setApplication(data);
      } catch (err: unknown) {
        const axiosError = err as { response?: { data?: { error?: string } }; message?: string };
        setError(axiosError.response?.data?.error ?? axiosError.message ?? 'Failed to load application.');
      } finally {
        setLoading(false);
      }
    };
    load();
  }, [id]);

  const copyText = async (text: string, label: string) => {
    try {
      await navigator.clipboard.writeText(text);
      showToast(`${label} copied to clipboard`, 'success');
    } catch {
      showToast(`Failed to copy ${label.toLowerCase()}`, 'error');
    }
  };

  const handleStatusChange = async (event: React.ChangeEvent<HTMLSelectElement>) => {
    if (!id || !application) return;
    const newStatus = event.target.value;
    setStatusUpdating(true);
    try {
      await updateApplicationStatus(id, newStatus);
      setApplication({ ...application, status: newStatus as ApplicationDetail['status'] });
      showToast('Status updated', 'success');
    } catch {
      showToast('Failed to update status', 'error');
    } finally {
      setStatusUpdating(false);
    }
  };

  if (loading) {
    return <LoadingSpinner message="Loading application details..." fullScreen />;
  }

  if (error || !application) {
    return (
      <div className="page-container">
        <EmptyState
          icon={XCircle}
          title="Application not found"
          description={error || 'This application may have been deleted.'}
          action={
            <Link to="/applications" className="rounded-xl bg-indigo-600 px-4 py-2 text-sm font-semibold text-white">
              Back to Applications
            </Link>
          }
        />
      </div>
    );
  }

  const emailContent = `Subject: ${application.emailSubject}\n\n${application.emailBody}`;

  return (
    <motion.div initial={{ opacity: 0 }} animate={{ opacity: 1 }} className="page-container">
      <Link
        to="/applications"
        className="mb-4 inline-flex items-center gap-2 text-sm font-medium text-indigo-600 hover:underline dark:text-indigo-400"
      >
        <ArrowLeft className="h-4 w-4" />
        Back to Applications
      </Link>

      <div className="mb-6 flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h1 className="text-2xl font-bold text-slate-900 dark:text-white">
            {application.companyName}
          </h1>
          <p className="mt-1 text-slate-500">{application.roleName}</p>
        </div>
        <div className="flex flex-wrap items-center gap-3">
          <StatusBadge status={application.status} />
          <select
            value={application.status}
            onChange={handleStatusChange}
            disabled={statusUpdating}
            className="rounded-xl border border-slate-200 bg-white px-3 py-2 text-sm dark:border-slate-700 dark:bg-slate-900"
          >
            {APPLICATION_STATUSES.map((s) => (
              <option key={s} value={s}>
                {s}
              </option>
            ))}
          </select>
        </div>
      </div>

      <div className="mb-4 flex flex-wrap gap-3">
        <button
          type="button"
          onClick={() => copyText(emailContent, 'Email')}
          className="inline-flex items-center gap-2 rounded-xl bg-indigo-600 px-4 py-2 text-sm font-semibold text-white hover:bg-indigo-700"
        >
          <Copy className="h-4 w-4" />
          Copy Email
        </button>
        <button
          type="button"
          onClick={() => copyText(application.linkedInMessage, 'LinkedIn message')}
          className="inline-flex items-center gap-2 rounded-xl border border-slate-200 px-4 py-2 text-sm font-medium hover:bg-slate-50 dark:border-slate-700 dark:hover:bg-slate-800"
        >
          <Copy className="h-4 w-4" />
          Copy LinkedIn Message
        </button>
      </div>

      <div className="grid gap-4 lg:grid-cols-2">
        <DetailCard icon={Building2} title="Company Details">
          <InfoRow label="Company" value={application.companyName} />
          <InfoRow label="Role" value={application.roleName} />
          <InfoRow label="AI Provider" value={application.aiProviderUsed} />
          <InfoRow
            label="Created"
            value={new Date(application.createdAt).toLocaleString()}
          />
        </DetailCard>

        <DetailCard icon={User} title="Recruiter Details">
          <InfoRow label="Email" value={application.recruiterEmail} />
        </DetailCard>
      </div>

      <DetailCard icon={Mail} title="Job Description" className="mt-4">
        <pre className="whitespace-pre-wrap text-sm leading-relaxed text-slate-700 dark:text-slate-300">
          {application.jobDescription}
        </pre>
      </DetailCard>

      <DetailCard title="Skills" className="mt-4">
        <div className="flex flex-wrap gap-2">
          {application.skills.map((skill) => (
            <span
              key={skill}
              className="rounded-lg bg-indigo-50 px-3 py-1 text-sm font-medium text-indigo-700 dark:bg-indigo-950 dark:text-indigo-300"
            >
              {skill}
            </span>
          ))}
        </div>
      </DetailCard>

      <DetailCard title="Generated Email" className="mt-4">
        <p className="mb-3 text-sm font-semibold text-slate-900 dark:text-white">
          {application.emailSubject}
        </p>
        <pre className="whitespace-pre-wrap text-sm leading-relaxed text-slate-700 dark:text-slate-300">
          {application.emailBody}
        </pre>
      </DetailCard>

      <DetailCard title="LinkedIn Message" className="mt-4">
        <pre className="whitespace-pre-wrap text-sm leading-relaxed text-slate-700 dark:text-slate-300">
          {application.linkedInMessage}
        </pre>
      </DetailCard>
    </motion.div>
  );
}

function DetailCard({
  title,
  icon: Icon,
  children,
  className = '',
}: {
  title: string;
  icon?: React.ComponentType<{ className?: string }>;
  children: React.ReactNode;
  className?: string;
}) {
  return (
    <div className={`glass-card p-5 ${className}`}>
      <div className="mb-4 flex items-center gap-2">
        {Icon && <Icon className="h-4 w-4 text-indigo-600 dark:text-indigo-400" />}
        <h3 className="font-semibold text-slate-900 dark:text-white">{title}</h3>
      </div>
      {children}
    </div>
  );
}

function InfoRow({ label, value }: { label: string; value: string }) {
  return (
    <div className="border-b border-slate-100 py-3 last:border-0 dark:border-slate-800">
      <p className="text-xs font-medium uppercase tracking-wide text-slate-500">{label}</p>
      <p className="mt-1 text-sm text-slate-900 dark:text-white">{value}</p>
    </div>
  );
}
