import { motion } from 'framer-motion';
import { Copy, Loader2, Sparkles } from 'lucide-react';
import { useState } from 'react';
import PageHeader from '../components/PageHeader';
import { useToast } from '../contexts/ToastContext';
import type { GenerateResult } from '../types';
import { generateApplication } from '../services/jobService';

export default function GenerateApplicationPage() {
  const { showToast } = useToast();
  const [recruiterEmail, setRecruiterEmail] = useState('');
  const [jobDescription, setJobDescription] = useState('');
  const [result, setResult] = useState<GenerateResult | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  const handleSubmit = async (event: React.FormEvent) => {
    event.preventDefault();
    setError('');
    setResult(null);

    if (jobDescription.trim().length < 50) {
      setError('Job description must be at least 50 characters.');
      return;
    }

    setLoading(true);

    try {
      const data = await generateApplication(recruiterEmail.trim(), jobDescription.trim());
      setResult(data);
      showToast('Application generated and saved!', 'success');
    } catch (err: unknown) {
      const axiosError = err as { response?: { data?: { error?: string } }; message?: string };
      const message = axiosError.response?.data?.error ?? axiosError.message ?? 'Generation failed.';
      setError(message);
      showToast(message, 'error');
    } finally {
      setLoading(false);
    }
  };

  const copyText = async (text: string, label: string) => {
    try {
      await navigator.clipboard.writeText(text);
      showToast(`${label} copied to clipboard`, 'success');
    } catch {
      showToast(`Failed to copy ${label.toLowerCase()}`, 'error');
    }
  };

  return (
    <motion.div initial={{ opacity: 0 }} animate={{ opacity: 1 }} className="page-container">
      <PageHeader
        title="Generate Application"
        description="Paste a job description and let AI craft your outreach."
      />

      <div className="glass-card p-6 sm:p-8">
        <form onSubmit={handleSubmit} className="space-y-5">
          <div>
            <label htmlFor="email" className="mb-1.5 block text-sm font-medium text-slate-700 dark:text-slate-300">
              Recruiter Email
            </label>
            <input
              id="email"
              type="email"
              placeholder="recruiter@company.com"
              value={recruiterEmail}
              onChange={(e) => setRecruiterEmail(e.target.value)}
              disabled={loading}
              required
              className="w-full rounded-xl border border-slate-200 bg-white px-4 py-2.5 text-sm outline-none ring-indigo-500 focus:ring-2 dark:border-slate-700 dark:bg-slate-900"
            />
          </div>

          <div>
            <label htmlFor="jd" className="mb-1.5 block text-sm font-medium text-slate-700 dark:text-slate-300">
              Job Description
            </label>
            <textarea
              id="jd"
              rows={10}
              placeholder="Paste the full job description here..."
              value={jobDescription}
              onChange={(e) => setJobDescription(e.target.value)}
              disabled={loading}
              required
              className="w-full resize-y rounded-xl border border-slate-200 bg-white px-4 py-3 text-sm outline-none ring-indigo-500 focus:ring-2 dark:border-slate-700 dark:bg-slate-900"
            />
          </div>

          {error && (
            <div className="rounded-xl border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700 dark:border-red-900 dark:bg-red-950 dark:text-red-300">
              {error}
            </div>
          )}

          <button
            type="submit"
            disabled={loading}
            className="flex w-full items-center justify-center gap-2 rounded-xl bg-indigo-600 px-4 py-3 text-sm font-semibold text-white hover:bg-indigo-700 disabled:opacity-60 sm:w-auto sm:min-w-[200px]"
          >
            {loading ? (
              <>
                <Loader2 className="h-4 w-4 animate-spin" />
                Generating...
              </>
            ) : (
              <>
                <Sparkles className="h-4 w-4" />
                Generate
              </>
            )}
          </button>
        </form>
      </div>

      {loading && (
        <div className="glass-card mt-6 flex items-center justify-center gap-3 p-12">
          <Loader2 className="h-8 w-8 animate-spin text-indigo-600" />
          <p className="text-sm font-medium text-slate-600 dark:text-slate-300">
            Analyzing job description with AI...
          </p>
        </div>
      )}

      {result && !loading && (
        <motion.div
          initial={{ opacity: 0, y: 12 }}
          animate={{ opacity: 1, y: 0 }}
          className="mt-6 space-y-4"
        >
          <div className="flex flex-wrap gap-3">
            <button
              type="button"
              onClick={() => copyText(`Subject: ${result.emailSubject}\n\n${result.emailBody}`, 'Email')}
              className="inline-flex items-center gap-2 rounded-xl border border-slate-200 px-4 py-2 text-sm font-medium hover:bg-slate-50 dark:border-slate-700 dark:hover:bg-slate-800"
            >
              <Copy className="h-4 w-4" />
              Copy Email
            </button>
            <button
              type="button"
              onClick={() => copyText(result.linkedInMessage, 'LinkedIn message')}
              className="inline-flex items-center gap-2 rounded-xl border border-slate-200 px-4 py-2 text-sm font-medium hover:bg-slate-50 dark:border-slate-700 dark:hover:bg-slate-800"
            >
              <Copy className="h-4 w-4" />
              Copy LinkedIn Message
            </button>
          </div>

          <div className="grid gap-4 md:grid-cols-2">
            <ResultCard title="Company Name" content={result.companyName} />
            <ResultCard title="Role Name" content={result.roleName} />
          </div>

          <ResultCard title="Required Skills">
            <ul className="flex flex-wrap gap-2">
              {result.skills.map((skill) => (
                <li
                  key={skill}
                  className="rounded-lg bg-indigo-50 px-3 py-1 text-sm font-medium text-indigo-700 dark:bg-indigo-950 dark:text-indigo-300"
                >
                  {skill}
                </li>
              ))}
            </ul>
          </ResultCard>

          <ResultCard title="Email Subject" content={result.emailSubject} />
          <ResultCard title="Email Body" content={result.emailBody} pre />
          <ResultCard title="LinkedIn Message" content={result.linkedInMessage} pre />
        </motion.div>
      )}
    </motion.div>
  );
}

function ResultCard({
  title,
  content,
  pre,
  children,
}: {
  title: string;
  content?: string;
  pre?: boolean;
  children?: React.ReactNode;
}) {
  return (
    <div className="glass-card p-5">
      <h3 className="mb-3 text-xs font-semibold uppercase tracking-wide text-slate-500">{title}</h3>
      {children ??
        (pre ? (
          <pre className="whitespace-pre-wrap text-sm leading-relaxed text-slate-700 dark:text-slate-300">
            {content}
          </pre>
        ) : (
          <p className="text-sm font-medium text-slate-900 dark:text-white">{content}</p>
        ))}
    </div>
  );
}
