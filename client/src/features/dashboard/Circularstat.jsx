import { Card } from "../../components/ui/primitives";

// A radial-progress gauge card. `percent` drives the ring fill (0-100).
// `value` is the big number shown in the center (defaults to `${percent}%`).
export default function CircularStat({
  icon: Icon,
  label,
  value,
  percent,
  accent = "99,102,241",
  size = 96,
  strokeWidth = 8,
}) {
  const radius = (size - strokeWidth) / 2;
  const circumference = 2 * Math.PI * radius;
  const clamped = Math.max(0, Math.min(100, percent ?? 0));
  const offset = circumference - (clamped / 100) * circumference;

  return (
    <Card className="flex items-center gap-4">
      <div className="relative shrink-0" style={{ width: size, height: size }}>
        <svg width={size} height={size} className="-rotate-90">
          <circle
            cx={size / 2}
            cy={size / 2}
            r={radius}
            fill="none"
            stroke={`rgba(${accent}, 0.15)`}
            strokeWidth={strokeWidth}
          />
          <circle
            cx={size / 2}
            cy={size / 2}
            r={radius}
            fill="none"
            stroke={`rgb(${accent})`}
            strokeWidth={strokeWidth}
            strokeLinecap="round"
            strokeDasharray={circumference}
            strokeDashoffset={offset}
            style={{ transition: "stroke-dashoffset 0.6s ease" }}
          />
        </svg>
        <div className="absolute inset-0 flex flex-col items-center justify-center">
          {Icon && <Icon size={16} style={{ color: `rgb(${accent})` }} />}
          <span className="text-sm font-semibold mt-0.5">
            {value ?? `${clamped}%`}
          </span>
        </div>
      </div>
      <div>
        <p className="text-sm font-medium">{label}</p>
        {percent != null && (
          <p className="text-xs text-[color:var(--text-muted)]">
            {clamped}% of total
          </p>
        )}
      </div>
    </Card>
  );
}
