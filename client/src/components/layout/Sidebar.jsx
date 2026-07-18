import { NavLink } from "react-router-dom";
import {
  LayoutDashboard,
  GraduationCap,
  Users2,
  CalendarClock,
  ClipboardList,
  Wallet,
  Banknote,
  MinusCircle,
  AlertCircle,
  ShieldCheck,
  UserCog,
  ListTree,
  BellRing,
  DatabaseBackup,
  KeyRound,
  Sun,
  Moon,
  X,
} from "lucide-react";
import clsx from "clsx";
import { PERMISSIONS } from "../../lib/permissions";
import { usePermission } from "../ui/PermissionGate";
import { useThemeStore } from "../../store/themeStore";
import logoDark from "./logo.png";
import logoLight from "./logolightmode.png";

const NAV_ITEMS = [
  {
    to: "/",
    label: "Dashboard",
    icon: LayoutDashboard,
    permission: PERMISSIONS.ViewDashboard,
    end: true,
  },
  {
    to: "/students",
    label: "Students",
    icon: GraduationCap,
    permission: PERMISSIONS.ViewStudents,
  },
  {
    to: "/groups",
    label: "Groups",
    icon: Users2,
    permission: PERMISSIONS.ViewGroups,
  },
  {
    to: "/sessions",
    label: "Sessions",
    icon: CalendarClock,
    permission: PERMISSIONS.ViewGroups,
  },
  {
    to: "/exams",
    label: "Exams",
    icon: ClipboardList,
    permission: PERMISSIONS.ViewExams,
  },
  {
    to: "/payments",
    label: "Payments",
    icon: Wallet,
    permission: PERMISSIONS.ViewPayments,
    end: true,
  },
  {
    to: "/payments/outstanding",
    label: "Outstanding",
    icon: AlertCircle,
    permission: PERMISSIONS.ViewPayments,
  },
  {
    to: "/deductions",
    label: "Deductions",
    icon: MinusCircle,
    permission: PERMISSIONS.ViewDeductions,
  },
  {
    to: "/cash-drawer",
    label: "Cash Drawer",
    icon: Banknote,
    permission: PERMISSIONS.ViewCashDrawer,
  },
  {
    to: "/notifications",
    label: "Notifications",
    icon: BellRing,
    permission: PERMISSIONS.ViewNotifications,
  },
  {
    to: "/lookups",
    label: "Lookups",
    icon: ListTree,
    permission: PERMISSIONS.ViewLookups,
  },
  {
    to: "/users",
    label: "Users",
    icon: UserCog,
    permission: PERMISSIONS.ViewUsers,
  },
  {
    to: "/roles",
    label: "Roles & Permissions",
    icon: ShieldCheck,
    permission: PERMISSIONS.ViewRoles,
  },
  {
    to: "/backup",
    label: "Backups",
    icon: DatabaseBackup,
    permission: PERMISSIONS.ManageBackup,
  },
  {
    to: "/license",
    label: "License",
    icon: KeyRound,
    permission: PERMISSIONS.ManageLicense,
  },
];

function NavItem({ item }) {
  const allowed = usePermission(item.permission);
  if (!allowed) return null;

  return (
    <NavLink
      to={item.to}
      end={item.end}
      className={({ isActive }) =>
        clsx(
          "flex items-center gap-3 px-3.5 py-2.5 rounded-xl text-sm font-medium transition-all",
          isActive
            ? "btn-gradient shadow-lg"
            : "text-[color:var(--text-secondary)] hover:bg-black/5 dark:hover:bg-white/5",
        )
      }
    >
      <item.icon size={18} strokeWidth={2.1} />
      {item.label}
    </NavLink>
  );
}

function NovexusLogo({ size = 26 }) {
  const theme = useThemeStore((s) => s.theme);
  const src = theme === "dark" ? logoDark : logoLight;

  return (
    <img
      src={src}
      alt="Novexus Solutions"
      style={{ height: size }}
      className="w-auto object-contain transition-opacity duration-200"
    />
  );
}

export default function Sidebar({ open, onClose }) {
  const theme = useThemeStore((s) => s.theme);
  const toggleTheme = useThemeStore((s) => s.toggle);

  return (
    <>
      {open && (
        <div
          className="fixed inset-0 z-40 bg-black/30 backdrop-blur-sm lg:hidden"
          onClick={onClose}
        />
      )}
      <aside
        className={clsx(
          "fixed lg:static inset-y-0 left-0 z-50 w-72 shrink-0 p-4 transition-transform duration-200 lg:translate-x-0",
          open ? "translate-x-0" : "-translate-x-full",
        )}
      >
        <div className="glass-panel h-full flex flex-col p-4">
          <div className="flex items-center justify-between px-1 mb-2">
            <div className="flex items-center gap-2.5">
              <div className="h-9 w-9 rounded-xl btn-gradient flex items-center justify-center font-bold text-sm">
                TA
              </div>
              <div className="leading-tight">
                <p className="font-semibold text-sm">Teacher Assistant</p>
                <p className="text-[11px] text-[color:var(--text-muted)]">
                  Managment System
                </p>
              </div>
            </div>
            <button
              onClick={onClose}
              className="lg:hidden p-1.5 rounded-lg hover:bg-black/5 dark:hover:bg-white/10"
            >
              <X size={18} />
            </button>
          </div>

          <nav className="flex-1 flex flex-col gap-1 mt-4 overflow-y-auto">
            {NAV_ITEMS.map((item) => (
              <NavItem key={item.to} item={item} />
            ))}
          </nav>

          <button
            onClick={toggleTheme}
            className="flex items-center gap-2 px-3 py-2 rounded-xl text-sm font-medium text-[color:var(--text-secondary)] hover:bg-black/5 dark:hover:bg-white/5 transition-colors mb-3"
          >
            {theme === "dark" ? <Sun size={16} /> : <Moon size={16} />}
            {theme === "dark" ? "Light mode" : "Dark mode"}
          </button>

          <div className="border-t border-black/5 dark:border-white/10 pt-0 flex flex-col gap-0">
            <NovexusLogo size={150} />
            <p className="text-[11px] text-[color:var(--text-muted)]">
              © {new Date().getFullYear()} Novexus Solutions. All rights
              reserved.
            </p>
          </div>
        </div>
      </aside>
    </>
  );
}
