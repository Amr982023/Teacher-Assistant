import clsx from 'clsx'

export function Card({ className, children, ...props }) {
  return (
    <div className={clsx('glass-panel p-5', className)} {...props}>
      {children}
    </div>
  )
}

export function Input({ label, error, className, ...props }) {
  return (
    <label className="flex flex-col gap-1.5 text-sm">
      {label && <span className="font-medium text-[color:var(--text-secondary)]">{label}</span>}
      <input
        className={clsx(
          'glass-input rounded-xl px-3.5 py-2.5 text-sm w-full transition-all',
          error && 'border-red-400/70',
          className
        )}
        {...props}
      />
      {error && <span className="text-xs text-red-500">{error}</span>}
    </label>
  )
}

export function Select({ label, error, className, children, ...props }) {
  return (
    <label className="flex flex-col gap-1.5 text-sm">
      {label && <span className="font-medium text-[color:var(--text-secondary)]">{label}</span>}
      <select
        className={clsx('glass-input rounded-xl px-3.5 py-2.5 text-sm w-full', error && 'border-red-400/70', className)}
        {...props}
      >
        {children}
      </select>
      {error && <span className="text-xs text-red-500">{error}</span>}
    </label>
  )
}

export function Badge({ tone = 'neutral', children }) {
  const tones = {
    neutral: 'bg-black/5 dark:bg-white/10 text-[color:var(--text-secondary)]',
    success: 'bg-green-500/15 text-green-600 dark:text-green-400',
    warning: 'bg-amber-500/15 text-amber-600 dark:text-amber-400',
    danger: 'bg-red-500/15 text-red-600 dark:text-red-400',
    accent: 'bg-[rgba(var(--accent),0.15)] text-[rgb(var(--accent))]',
  }
  return (
    <span className={clsx('inline-flex items-center px-2.5 py-1 rounded-full text-xs font-medium', tones[tone])}>
      {children}
    </span>
  )
}

export function Spinner({ className }) {
  return (
    <div
      className={clsx(
        'animate-spin rounded-full border-2 border-current border-t-transparent h-5 w-5 opacity-70',
        className
      )}
    />
  )
}

export function EmptyState({ title, subtitle, icon: Icon, action }) {
  return (
    <div className="flex flex-col items-center justify-center text-center py-16 gap-3">
      {Icon && (
        <div className="glass rounded-2xl p-4 text-[rgb(var(--accent))]">
          <Icon size={28} />
        </div>
      )}
      <p className="font-semibold">{title}</p>
      {subtitle && <p className="text-sm text-[color:var(--text-muted)] max-w-sm">{subtitle}</p>}
      {action}
    </div>
  )
}
