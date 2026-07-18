import { useState } from "react";
import { Outlet, useLocation } from "react-router-dom";
import Sidebar from "./Sidebar";
import Topbar from "./Topbar";
import Footer from "./Footer";

const TITLES = {
  "/": "Dashboard",
  "/students": "Students",
  "/groups": "Groups",
  "/sessions": "Sessions",
  "/exams": "Exams",
  "/payments": "Payments",
  "/payments/outstanding": "Outstanding Payments",
  "/deductions": "Deductions",
  "/cash-drawer": "Cash Drawer",
  "/notifications": "Notifications",
  "/lookups": "Lookups",
  "/users": "Users",
  "/roles": "Roles & Permissions",
  "/backup": "Backups",
  "/license": "License",
};

export default function AppLayout() {
  const [sidebarOpen, setSidebarOpen] = useState(false);
  const location = useLocation();
  const title = TITLES[location.pathname] || "Center App";

  return (
    <div className="relative min-h-screen flex">
      <div className="ambient-blobs" />
      <Sidebar open={sidebarOpen} onClose={() => setSidebarOpen(false)} />
      <div className="flex-1 flex flex-col p-4 lg:pl-0 relative z-10 min-w-0">
        <div className="lg:pl-4">
          <Topbar onMenuClick={() => setSidebarOpen(true)} title={title} />
        </div>
        <main className="flex-1 lg:pl-4">
          <Outlet />
        </main>
        <div className="lg:pl-4">
          <Footer />
        </div>
      </div>
    </div>
  );
}
