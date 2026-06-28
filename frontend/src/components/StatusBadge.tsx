import type { ApplicationStatus } from '../types';

const styles: Record<ApplicationStatus, string> = {
  Draft: 'bg-slate-100 text-slate-700 dark:bg-slate-800 dark:text-slate-300',
  Applied: 'bg-blue-100 text-blue-700 dark:bg-blue-950 dark:text-blue-300',
  Interview: 'bg-amber-100 text-amber-800 dark:bg-amber-950 dark:text-amber-300',
  Rejected: 'bg-red-100 text-red-700 dark:bg-red-950 dark:text-red-300',
  Offer: 'bg-emerald-100 text-emerald-700 dark:bg-emerald-950 dark:text-emerald-300',
};

export default function StatusBadge({ status }: { status: string }) {
  const className = styles[status as ApplicationStatus] ?? styles.Draft;

  return (
    <span className={`inline-flex rounded-full px-2.5 py-1 text-xs font-semibold ${className}`}>
      {status}
    </span>
  );
}
