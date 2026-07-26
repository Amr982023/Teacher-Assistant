import { useState } from "react";
import { Menu, LogOut, User, UserCircle } from "lucide-react";
import { useNavigate } from "react-router-dom";
import { useAuthStore } from "../../store/authStore";

export default function Topbar({ onMenuClick, title }) {
  const user = useAuthStore((s) => s.user);
  const logout = useAuthStore((s) => s.logout);
  const [open, setOpen] = useState(false);
  const navigate = useNavigate();

  return (
    <header className="glass-panel flex items-center justify-between px-4 py-3 mb-6 sticky top-4 z-30">
      <div className="flex items-center gap-3">
        <button
          onClick={onMenuClick}
          className="lg:hidden p-2 rounded-xl hover:bg-black/5 dark:hover:bg-white/10"
        >
          <Menu size={20} />
        </button>
        <h2 className="font-semibold hidden sm:block">{title}</h2>
      </div>

      <div className="relative">
        <button
          onClick={() => setOpen((o) => !o)}
          className="flex items-center gap-2.5 px-2 py-1.5 rounded-xl hover:bg-black/5 dark:hover:bg-white/10 transition-colors"
        >
          <div className="h-8 w-8 rounded-full btn-gradient flex items-center justify-center text-xs font-semibold">
            {user?.fullName?.slice(0, 1)?.toUpperCase() || <User size={14} />}
          </div>
          <div className="hidden sm:block text-left leading-tight">
            <p className="text-sm font-medium">{user?.fullName}</p>
            <p className="text-[11px] text-[color:var(--text-muted)]">
              {user?.roleName || "No role"}
            </p>
          </div>
        </button>

        {open && (
          <>
            <div
              className="fixed inset-0 z-10"
              onClick={() => setOpen(false)}
            />
            <div className="absolute right-0 mt-2 w-48 glass-panel p-1.5 z-20">
              <button
                onClick={() => {
                  setOpen(false);
                  navigate("../features/users/ProfilePage");
                }}
                className="w-full flex items-center gap-2 px-3 py-2 rounded-lg text-sm hover:bg-black/5 dark:hover:bg-white/10 transition-colors"
              >
                <UserCircle size={16} /> Profile
              </button>
              <button
                onClick={logout}
                className="w-full flex items-center gap-2 px-3 py-2 rounded-lg text-sm text-red-500 hover:bg-red-500/10 transition-colors"
              >
                <LogOut size={16} /> Sign out
              </button>
            </div>
          </>
        )}
      </div>
    </header>
  );
}
