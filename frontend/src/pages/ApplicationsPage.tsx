import { motion } from 'framer-motion';
import { Briefcase, Eye, Search, Trash2, XCircle } from 'lucide-react';
import { useEffect, useMemo, useState } from 'react';
import { Link } from 'react-router-dom';
import ConfirmDialog from '../components/ConfirmDialog';
import EmptyState from '../components/EmptyState';
import LoadingSkeleton from '../components/LoadingSkeleton';
import PageHeader from '../components/PageHeader';
import StatusBadge from '../components/StatusBadge';
import { useToast } from '../contexts/ToastContext';
import { APPLICATION_STATUSES, type ApplicationSummary } from '../types';
import { deleteApplication, getApplications } from '../services/applicationService';

export default function ApplicationsPage() {
  const { showToast } = useToast();
  const [applications, setApplications] = useState<ApplicationSummary[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [companySearch, setCompanySearch] = useState('');
  const [roleSearch, setRoleSearch] = useState('');
  const [statusFilter, setStatusFilter] = useState('All');
  const [deleteTarget, setDeleteTarget] = useState<ApplicationSummary | null>(null);
  const [deleting, setDeleting] = useState(false);

  const loadApplications = async () => {
    setLoading(true);
    setError('');
    try {
      const data = await getApplications();
      setApplications(data);
    } catch (err: unknown) {
      const axiosError = err as { message?: string };
      setError(axiosError.message ?? 'Failed to load applications.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadApplications();
  }, []);

  const filtered = useMemo(() => {
    return applications.filter((app) => {
      const companyMatch = app.companyName.toLowerCase().includes(companySearch.toLowerCase());
      const roleMatch = app.roleName.toLowerCase().includes(roleSearch.toLowerCase());
      const statusMatch = statusFilter === 'All' || app.status === statusFilter;
      return companyMatch && roleMatch && statusMatch;
    });
  }, [applications, companySearch, roleSearch, statusFilter]);

  const handleDelete = async () => {
    if (!deleteTarget) return;
    setDeleting(true);
    try {
      await deleteApplication(deleteTarget.id);
      setApplications((prev) => prev.filter((a) => a.id !== deleteTarget.id));
      showToast('Application deleted', 'success');
      setDeleteTarget(null);
    } catch {
      showToast('Failed to delete application', 'error');
    } finally {
      setDeleting(false);
    }
  };

  const formatDate = (date: string) =>
    new Date(date).toLocaleString(undefined, { dateStyle: 'medium', timeStyle: 'short' });

  return (
    <motion.div initial={{ opacity: 0 }} animate={{ opacity: 1 }} className="page-container">
      <PageHeader
        title="Applications"
        description="Browse, search, and manage your saved applications."
      />

      <div className="glass-card p-4 sm:p-5">
        <div className="grid gap-3 md:grid-cols-3">
          <div className="relative">
            <Search className="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400" />
            <input
              type="text"
              placeholder="Search by company..."
              value={companySearch}
              onChange={(e) => setCompanySearch(e.target.value)}
              className="w-full rounded-xl border border-slate-200 bg-white py-2.5 pl-10 pr-3 text-sm outline-none ring-indigo-500 focus:ring-2 dark:border-slate-700 dark:bg-slate-900"
            />
          </div>
          <div className="relative">
            <Search className="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-slate-400" />
            <input
              type="text"
              placeholder="Search by role..."
              value={roleSearch}
              onChange={(e) => setRoleSearch(e.target.value)}
              className="w-full rounded-xl border border-slate-200 bg-white py-2.5 pl-10 pr-3 text-sm outline-none ring-indigo-500 focus:ring-2 dark:border-slate-700 dark:bg-slate-900"
            />
          </div>
          <select
            value={statusFilter}
            onChange={(e) => setStatusFilter(e.target.value)}
            className="rounded-xl border border-slate-200 bg-white px-3 py-2.5 text-sm outline-none ring-indigo-500 focus:ring-2 dark:border-slate-700 dark:bg-slate-900"
          >
            <option value="All">All Statuses</option>
            {APPLICATION_STATUSES.map((s) => (
              <option key={s} value={s}>
                {s}
              </option>
            ))}
          </select>
        </div>
      </div>

      {loading ? (
        <LoadingSkeleton rows={5} />
      ) : error ? (
        <EmptyState icon={XCircle} title="Error loading applications" description={error} />
      ) : filtered.length === 0 ? (
        <EmptyState
          icon={Briefcase}
          title="No applications found"
          description={
            applications.length === 0
              ? 'Generate your first application to build your history.'
              : 'Try adjusting your search or filter criteria.'
          }
          action={
            applications.length === 0 ? (
              <Link to="/" className="rounded-xl bg-indigo-600 px-4 py-2 text-sm font-semibold text-white">
                Generate Application
              </Link>
            ) : undefined
          }
        />
      ) : (
        <div className="glass-card overflow-hidden">
          <div className="overflow-x-auto">
            <table className="w-full text-left text-sm">
              <thead className="bg-slate-50 text-xs uppercase text-slate-500 dark:bg-slate-800/50">
                <tr>
                  <th className="px-6 py-3 font-medium">Company</th>
                  <th className="px-6 py-3 font-medium">Role</th>
                  <th className="px-6 py-3 font-medium">Status</th>
                  <th className="px-6 py-3 font-medium">Created</th>
                  <th className="px-6 py-3 font-medium">Actions</th>
                </tr>
              </thead>
              <tbody>
                {filtered.map((app) => (
                  <tr key={app.id} className="border-t border-slate-100 dark:border-slate-800">
                    <td className="px-6 py-4 font-medium text-slate-900 dark:text-white">{app.companyName}</td>
                    <td className="px-6 py-4 text-slate-600 dark:text-slate-300">{app.roleName}</td>
                    <td className="px-6 py-4">
                      <StatusBadge status={app.status} />
                    </td>
                    <td className="px-6 py-4 text-slate-500">{formatDate(app.createdAt)}</td>
                    <td className="px-6 py-4">
                      <div className="flex gap-3">
                        <Link
                          to={`/applications/${app.id}`}
                          className="inline-flex items-center gap-1 text-indigo-600 hover:underline dark:text-indigo-400"
                        >
                          <Eye className="h-4 w-4" />
                          View
                        </Link>
                        <button
                          type="button"
                          onClick={() => setDeleteTarget(app)}
                          className="inline-flex items-center gap-1 text-red-600 hover:underline dark:text-red-400"
                        >
                          <Trash2 className="h-4 w-4" />
                          Delete
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}

      <ConfirmDialog
        open={Boolean(deleteTarget)}
        title="Delete application?"
        message={`This will permanently remove the application for ${deleteTarget?.companyName ?? 'this role'}.`}
        loading={deleting}
        onConfirm={handleDelete}
        onCancel={() => setDeleteTarget(null)}
      />
    </motion.div>
  );
}
