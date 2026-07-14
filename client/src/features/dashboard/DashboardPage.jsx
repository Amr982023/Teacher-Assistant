import { useEffect, useState } from 'react'
import { GraduationCap, Users2, UserCog, CalendarClock, ClipboardList, Wallet } from 'lucide-react'
import { dashboardApi } from '../../api/endpoints'
import { Card, Spinner } from '../../components/ui/primitives'
import PageHeader from '../../components/ui/PageHeader'
import { useAuthStore } from '../../store/authStore'

function StatCard({ icon: Icon, label, value, accent }) {
  return (
    <Card className="flex items-center gap-4">
      <div
        className="h-12 w-12 rounded-2xl flex items-center justify-center shrink-0"
        style={{ background: `rgba(${accent}, 0.15)`, color: `rgb(${accent})` }}
      >
        <Icon size={22} />
      </div>
      <div>
        <p className="text-2xl font-semibold tracking-tight">{value}</p>
        <p className="text-sm text-[color:var(--text-muted)]">{label}</p>
      </div>
    </Card>
  )
}

export default function DashboardPage() {
  const [stats, setStats] = useState(null)
  const user = useAuthStore((s) => s.user)

  useEffect(() => {
    dashboardApi.stats().then(setStats).catch(() => setStats(null))
  }, [])

  return (
    <div>
      <PageHeader
        title={`Welcome back, ${user?.firstName || ''}`}
        subtitle="Here's what's happening at your center today."
      />

      {!stats ? (
        <div className="flex justify-center py-16">
          <Spinner />
        </div>
      ) : (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
          <StatCard icon={GraduationCap} label="Total students" value={stats.totalStudents} accent="99,102,241" />
          <StatCard icon={Users2} label="Active groups" value={stats.totalGroups} accent="56,189,248" />
          <StatCard icon={UserCog} label="Staff accounts" value={stats.totalUsers} accent="168,85,247" />
          <StatCard icon={CalendarClock} label="Sessions this week" value={stats.sessionsThisWeek} accent="34,197,94" />
          <StatCard icon={ClipboardList} label="Upcoming exams" value={stats.upcomingExams} accent="245,158,11" />
          <StatCard
            icon={Wallet}
            label="Payments this month"
            value={new Intl.NumberFormat(undefined, { style: 'currency', currency: 'USD' }).format(stats.paymentsThisMonth)}
            accent="239,68,68"
          />
        </div>
      )}
    </div>
  )
}
