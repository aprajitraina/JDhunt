import { motion } from 'framer-motion';
import { Bot, CheckCircle2, Settings, User, XCircle } from 'lucide-react';
import PageHeader from '../components/PageHeader';
import { getUsername } from '../services/authService';

interface ProviderCardProps {
  name: string;
  description: string;
  role: string;
}

function ProviderCard({ name, description, role }: ProviderCardProps) {
  return (
    <div className="glass-card p-5">
      <div className="flex items-start justify-between">
        <div className="flex items-center gap-3">
          <div className="rounded-xl bg-indigo-50 p-2.5 text-indigo-600 dark:bg-indigo-950 dark:text-indigo-400">
            <Bot className="h-5 w-5" />
          </div>
          <div>
            <h3 className="font-semibold text-slate-900 dark:text-white">{name}</h3>
            <p className="text-xs text-slate-500">{role}</p>
          </div>
        </div>
        <span className="inline-flex items-center gap-1 rounded-full bg-emerald-100 px-2.5 py-1 text-xs font-semibold text-emerald-700 dark:bg-emerald-950 dark:text-emerald-300">
          <CheckCircle2 className="h-3.5 w-3.5" />
          Available
        </span>
      </div>
      <p className="mt-4 text-sm text-slate-500 dark:text-slate-400">{description}</p>
    </div>
  );
}

export default function SettingsPage() {
  const username = getUsername();

  return (
    <motion.div initial={{ opacity: 0 }} animate={{ opacity: 1 }} className="page-container">
      <PageHeader
        title="Settings"
        description="Account and AI provider configuration overview."
      />

      <div className="glass-card p-6">
        <div className="flex items-center gap-3">
          <div className="rounded-xl bg-slate-100 p-3 dark:bg-slate-800">
            <User className="h-5 w-5 text-slate-600 dark:text-slate-300" />
          </div>
          <div>
            <p className="text-sm text-slate-500">Authenticated User</p>
            <p className="text-lg font-semibold text-slate-900 dark:text-white">{username}</p>
          </div>
        </div>
      </div>

      <div>
        <h2 className="mb-4 flex items-center gap-2 text-lg font-semibold text-slate-900 dark:text-white">
          <Settings className="h-5 w-5" />
          AI Provider Status
        </h2>
        <p className="mb-4 text-sm text-slate-500 dark:text-slate-400">
          Providers are configured on the API server via appsettings.json. The orchestrator uses
          OpenAI first, then falls back to Gemini automatically.
        </p>

        <div className="grid gap-4 md:grid-cols-2">
          <ProviderCard
            name="OpenAI"
            role="Primary Provider"
            description="GPT models for job analysis and content generation. Used when API key is configured."
          />
          <ProviderCard
            name="Gemini"
            role="Fallback Provider"
            description="Google Gemini 2.5 Flash used when OpenAI is unavailable or fails."
          />
        </div>

        <div className="mt-4 flex items-start gap-2 rounded-xl border border-amber-200 bg-amber-50 p-4 text-sm text-amber-800 dark:border-amber-900 dark:bg-amber-950 dark:text-amber-200">
          <XCircle className="mt-0.5 h-4 w-4 shrink-0" />
          <p>
            Provider availability is managed server-side. If generation fails, verify{' '}
            <code className="rounded bg-amber-100 px-1 dark:bg-amber-900">OpenAI:ApiKey</code> and{' '}
            <code className="rounded bg-amber-100 px-1 dark:bg-amber-900">Gemini:ApiKey</code> in
            the API configuration.
          </p>
        </div>
      </div>
    </motion.div>
  );
}
