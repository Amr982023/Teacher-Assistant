export default function NovexusLogo({ size = 28, withWordmark = true, className = '' }) {
  return (
    <div className={`flex items-center gap-2.5 ${className}`}>
      <svg width={size} height={size} viewBox="0 0 40 40" fill="none" xmlns="http://www.w3.org/2000/svg">
        <defs>
          <linearGradient id="nvx-grad" x1="0" y1="0" x2="40" y2="40" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="rgb(99,102,241)" />
            <stop offset="55%" stopColor="rgb(56,189,248)" />
            <stop offset="100%" stopColor="rgb(168,85,247)" />
          </linearGradient>
        </defs>
        <rect x="1" y="1" width="38" height="38" rx="11" fill="url(#nvx-grad)" opacity="0.16" />
        <rect x="1" y="1" width="38" height="38" rx="11" stroke="url(#nvx-grad)" strokeWidth="1.5" />
        <path d="M12 28V12h3.4l9.2 12.2V12H28v16h-3.4L15.4 15.8V28H12z" fill="url(#nvx-grad)" />
      </svg>
      {withWordmark && (
        <div className="leading-tight">
          <p className="text-sm font-semibold tracking-tight">Novexus</p>
          <p className="text-[10px] uppercase tracking-[0.2em] text-[color:var(--text-muted)] -mt-0.5">Solutions</p>
        </div>
      )}
    </div>
  )
}
