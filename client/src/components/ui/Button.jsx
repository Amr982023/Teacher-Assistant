import clsx from 'clsx'

const variants = {
  primary: 'btn-gradient',
  glass: 'glass text-[color:var(--text-primary)] hover:brightness-105',
  ghost: 'bg-transparent hover:bg-black/5 dark:hover:bg-white/5 text-[color:var(--text-secondary)]',
  danger: 'bg-red-500/90 text-white hover:bg-red-500 shadow-lg shadow-red-500/20',
}

export default function Button({
  as: As = 'button',
  variant = 'primary',
  size = 'md',
  className,
  children,
  icon: Icon,
  ...props
}) {
  const sizes = {
    sm: 'text-xs px-3 py-1.5 rounded-lg gap-1.5',
    md: 'text-sm px-4 py-2.5 rounded-xl gap-2',
    lg: 'text-base px-5 py-3 rounded-2xl gap-2',
  }

  return (
    <As
      className={clsx(
        'inline-flex items-center justify-center font-medium transition-all duration-150',
        'active:scale-[0.97] disabled:opacity-50 disabled:pointer-events-none select-none',
        variants[variant],
        sizes[size],
        className
      )}
      {...props}
    >
      {Icon && <Icon size={16} strokeWidth={2.25} />}
      {children}
    </As>
  )
}
