import { useEffect, useState } from "react";
import {
  GraduationCap,
  Users2,
  UserCog,
  CalendarClock,
  ClipboardList,
  Wallet,
  UsersRound,
  Mars,
  Venus,
  MailX,
  Layers,
  CheckCircle2,
  XCircle,
  CalendarDays,
  Sun,
  CalendarRange,
  History,
  TrendingUp,
  TrendingDown,
  PiggyBank,
} from "lucide-react";
import { dashboardApi } from "../../api/endpoints";
import { Card, Spinner } from "../../components/ui/primitives";
import PageHeader from "../../components/ui/PageHeader";
import CircularStat from "../../features/dashboard/Circularstat";
import { useAuthStore } from "../../store/authStore";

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
  );
}

const currency = (n) =>
  new Intl.NumberFormat(undefined, {
    style: "currency",
    currency: "USD",
  }).format(n ?? 0);

const TABS = [
  { key: "overview", label: "Overview" },
  { key: "students", label: "Students" },
  { key: "groups", label: "Groups" },
  { key: "sessions", label: "Sessions" },
  { key: "payments", label: "Payments" },
];

export default function DashboardPage() {
  const [tab, setTab] = useState("overview");
  const [stats, setStats] = useState(null);
  const [tabData, setTabData] = useState({});
  const [tabLoading, setTabLoading] = useState(false);
  const user = useAuthStore((s) => s.user);

  useEffect(() => {
    dashboardApi
      .stats()
      .then(setStats)
      .catch(() => setStats(null));
  }, []);

  useEffect(() => {
    if (tab === "overview" || tabData[tab]) return;
    setTabLoading(true);
    dashboardApi[tab]()
      .then((data) => setTabData((prev) => ({ ...prev, [tab]: data })))
      .catch(() => setTabData((prev) => ({ ...prev, [tab]: null })))
      .finally(() => setTabLoading(false));
  }, [tab]); // eslint-disable-line react-hooks/exhaustive-deps

  const students = tabData.students;
  const groups = tabData.groups;
  const sessions = tabData.sessions;
  const payments = tabData.payments;

  return (
    <div>
      <PageHeader
        title={`Welcome back, ${user?.firstName || ""}`}
        subtitle="Here's what's happening at your center today."
      />

      <div className="flex gap-2 mb-4 flex-wrap">
        {TABS.map((t) => (
          <button
            key={t.key}
            onClick={() => setTab(t.key)}
            className={`px-4 py-2 rounded-lg text-sm ${
              tab === t.key
                ? "bg-black/10 dark:bg-white/10 font-medium"
                : "hover:bg-black/5 dark:hover:bg-white/10"
            }`}
          >
            {t.label}
          </button>
        ))}
      </div>

      {tab === "overview" &&
        (!stats ? (
          <div className="flex justify-center py-16">
            <Spinner />
          </div>
        ) : (
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
            <StatCard
              icon={GraduationCap}
              label="Total students"
              value={stats.totalStudents}
              accent="99,102,241"
            />
            <StatCard
              icon={Users2}
              label="Active groups"
              value={stats.totalGroups}
              accent="56,189,248"
            />
            <StatCard
              icon={UserCog}
              label="Staff accounts"
              value={stats.totalUsers}
              accent="168,85,247"
            />
            <StatCard
              icon={CalendarClock}
              label="Sessions this week"
              value={stats.sessionsThisWeek}
              accent="34,197,94"
            />
            <StatCard
              icon={ClipboardList}
              label="Upcoming exams"
              value={stats.upcomingExams}
              accent="245,158,11"
            />
            <StatCard
              icon={Wallet}
              label="Payments this month"
              value={currency(stats.paymentsThisMonth)}
              accent="239,68,68"
            />
          </div>
        ))}

      {tab !== "overview" && tabLoading && (
        <div className="flex justify-center py-16">
          <Spinner />
        </div>
      )}

      {tab === "students" && students && !tabLoading && (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
          <StatCard
            icon={UsersRound}
            label="Total students"
            value={students.totalStudents}
            accent="99,102,241"
          />
          <CircularStat
            icon={Mars}
            label="Male students"
            percent={students.malePercent}
            value={students.maleCount}
            accent="56,189,248"
          />
          <CircularStat
            icon={Venus}
            label="Female students"
            percent={students.femalePercent}
            value={students.femaleCount}
            accent="236,72,153"
          />
          <CircularStat
            icon={MailX}
            label="Missing email"
            percent={students.withoutEmailPercent}
            value={students.studentsWithoutEmail}
            accent="245,158,11"
          />
        </div>
      )}

      {tab === "groups" && groups && !tabLoading && (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
          <StatCard
            icon={Layers}
            label="Total groups"
            value={groups.totalGroups}
            accent="99,102,241"
          />
          <CircularStat
            icon={CheckCircle2}
            label="Active groups"
            percent={groups.activePercent}
            value={groups.activeGroups}
            accent="34,197,94"
          />
          <StatCard
            icon={XCircle}
            label="Inactive groups"
            value={groups.inactiveGroups}
            accent="239,68,68"
          />
          <StatCard
            icon={UsersRound}
            label="Avg. students / group"
            value={groups.avgStudentsPerGroup}
            accent="56,189,248"
          />
        </div>
      )}

      {tab === "sessions" && sessions && !tabLoading && (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
          <StatCard
            icon={Sun}
            label="Today"
            value={sessions.sessionsToday}
            accent="245,158,11"
          />
          <StatCard
            icon={CalendarDays}
            label="This week"
            value={sessions.sessionsThisWeek}
            accent="34,197,94"
          />
          <StatCard
            icon={CalendarRange}
            label="This month"
            value={sessions.sessionsThisMonth}
            accent="56,189,248"
          />
          <StatCard
            icon={History}
            label="Past 30 days"
            value={sessions.sessionsPast30Days}
            accent="168,85,247"
          />
        </div>
      )}

      {tab === "payments" && payments && !tabLoading && (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
          <StatCard
            icon={TrendingUp}
            label="Payments this month"
            value={currency(payments.paymentsThisMonth)}
            accent="34,197,94"
          />
          <StatCard
            icon={TrendingUp}
            label="Payments this week"
            value={currency(payments.paymentsThisWeek)}
            accent="56,189,248"
          />
          <StatCard
            icon={TrendingDown}
            label="Deductions this month"
            value={currency(payments.deductionsThisMonth)}
            accent="239,68,68"
          />
          <StatCard
            icon={PiggyBank}
            label="Net cash this month"
            value={currency(payments.netCashThisMonth)}
            accent="168,85,247"
          />
          <StatCard
            icon={Wallet}
            label="Current cash balance"
            value={currency(payments.currentCashBalance)}
            accent="99,102,241"
          />
        </div>
      )}
    </div>
  );
}
