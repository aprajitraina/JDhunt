import { motion } from 'framer-motion';
import {
  Briefcase,
  Calendar,
  CheckCircle2,
  FileText,
  MessageSquare,
  Send,
  Sparkles,
  XCircle,
} from 'lucide-react';
import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import EmptyState from '../components/EmptyState';
import LoadingSkeleton from '../components/LoadingSkeleton';
import PageHeader from '../components/PageHeader';
import StatsCard from '../components/StatsCard';
import StatusBadge from '../components/StatusBadge';
import type { ApplicationSummary, DashboardStats } from '../types';
import { getApplications, getDashboardStats } from '../services/applicationService';

export default function DashboardPage() {
  const [stats, setStats] = useState<DashboardStats | null>(null);
  const [recent, setRecent] = useState<ApplicationSummary[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    const load = async () => {
      setLoading(true);
      setError('');
      try {
        const [statsData, apps] = await Promise.all([getDashboardStats(), getApplications()]);
        setStats(statsData);
        setRecent(apps.slice(0, 5));
      } catch (err: unknown) {
        const axiosError = err as { message?: string };
        setError(axiosError.message ?? 'Failed to load dashboard.');
      } finally {
        setLoading(false);
      }
    };
    load();
  }, []);

  const formatDate = (date: string) =>
    new Date(date).toLocaleDateString(undefined, { dateStyle: 'medium' });

  if (loading) {
    return (
      <div className="page-container">
        <LoadingSkeleton rows={2} />
        <div className="mt-6 grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
          {Array.from({ length: 6 }).map((_, i) => (
            <div key={i} className="h-28 animate-pulse rounded-2xl bg-slate-200 dark:bg-slate-800" />
          ))}
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="page-container">
        <EmptyState
          icon={XCircle}
          title="Unable to load dashboard"
          description={error}
          action={
            <button
              type="button"
              onClick={() => window.location.reload()}
              className="rounded-xl bg-indigo-600 px-4 py-2 text-sm font-semibold text-white"
            >
              Retry
            </button>
          }
        />
      </div>
    );
  }

  return (
    <motion.div
      initial={{ opacity: 0, y: 8 }}
      animate={{ opacity: 1, y: 0 }}
      className="page-container"
    >
      <PageHeader
        title="Dashboard"
        description="Track your job application pipeline at a glance."
        action={
          <Link
            to="/"
            className="inline-flex items-center gap-2 rounded-xl bg-indigo-600 px-4 py-2.5 text-sm font-semibold text-white hover:bg-indigo-700"
          >
            <Sparkles className="h-4 w-4" />
            Generate
          </Link>
        }
      />

      {stats && (
        <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
          <StatsCard label="Total Applications" value={stats.totalApplications} icon={Briefcase} />
          <StatsCard label="Draft" value={stats.draft} icon={FileText} accent="text-slate-600" />
          <StatsCard label="Applied" value={stats.applied} icon={Send} accent="text-blue-600" />
          <StatsCard label="Interview" value={stats.interview} icon={Calendar} accent="text-amber-600" />
          <StatsCard label="Rejected" value={stats.rejected} icon={XCircle} accent="text-red-600" />
          <StatsCard label="Offer" value={stats.offer} icon={CheckCircle2} accent="text-emerald-600" />
        </div>
      )}

      <div className="glass-card overflow-hidden">
        <div className="border-b border-slate-200 px-6 py-4 dark:border-slate-800">
          <h3 className="font-semibold text-slate-900 dark:text-white">Recent Applications</h3>
        </div>

        {recent.length === 0 ? (
          <div className="p-6">
            <EmptyState
              icon={MessageSquare}
              title="No applications yet"
              description="Generate your first application to see it here."
              action={
                <Link to="/" className="rounded-xl bg-indigo-600 px-4 py-2 text-sm font-semibold text-white">
                  Get Started
                </Link>
              }
            />
          </div>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full text-left text-sm">
              <thead className="bg-slate-50 text-xs uppercase text-slate-500 dark:bg-slate-800/50">
                <tr>
                  <th className="px-6 py-3 font-medium">Company</th>
                  <th className="px-6 py-3 font-medium">Role</th>
                  <th className="px-6 py-3 font-medium">Status</th>
                  <th className="px-6 py-3 font-medium">Date</th>
                </tr>
              </thead>
              <tbody>
                {recent.map((app) => (
                  <tr key={app.id} className="border-t border-slate-100 dark:border-slate-800">
                    <td className="px-6 py-4 font-medium text-slate-900 dark:text-white">{app.companyName}</td>
                    <td className="px-6 py-4 text-slate-600 dark:text-slate-300">{app.roleName}</td>
                    <td className="px-6 py-4">
                      <StatusBadge status={app.status} />
                    </td>
                    <td className="px-6 py-4 text-slate-500">{formatDate(app.createdAt)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </motion.div>
  );
}
