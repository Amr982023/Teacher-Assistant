import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import ProtectedRoute from "./app/ProtectedRoute";
import AppLayout from "./components/layout/AppLayout";
import AuthPage from "./features/auth/AuthPage";
import DashboardPage from "./features/dashboard/DashboardPage";
import StudentsPage from "./features/students/StudentsPage";
import GroupsPage from "./features/groups/GroupsPage";
import SessionsPage from "./features/sessions/SessionsPage";
import ExamsPage from "./features/exams/ExamsPage";
import PaymentsPage from "./features/payments/PaymentsPage";
import OutstandingPaymentsPage from "./features/payments/OutstandingPaymentsPage";
import DeductionsPage from "./features/Deduction/Deductionspage";
import CashDrawerPage from "./features/dashboard/Cashdrawerpage";
import UsersPage from "./features/users/UsersPage";
import RolesPage from "./features/roles/RolesPage";
import LookupsPage from "./features/lookups/LookupsPage";
import NotificationsPage from "./features/notifications/NotificationsPage";
import LicensePage from "./features/license/LicensePage";
import BackupPage from "./features/backup/BackupPage";
import AttendancePage from "./features/Attendance/AttendancePage";

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/auth" element={<AuthPage />} />

        <Route element={<ProtectedRoute />}>
          <Route element={<AppLayout />}>
            <Route path="/" element={<DashboardPage />} />
            <Route path="/students" element={<StudentsPage />} />
            <Route path="/groups" element={<GroupsPage />} />
            <Route path="/sessions" element={<SessionsPage />} />
            <Route
              path="/sessions/:sessionId/attendance"
              element={<AttendancePage />}
            />

            <Route path="/exams" element={<ExamsPage />} />
            <Route path="/payments" element={<PaymentsPage />} />
            <Route
              path="/payments/outstanding"
              element={<OutstandingPaymentsPage />}
            />
            <Route path="/deductions" element={<DeductionsPage />} />
            <Route path="/cash-drawer" element={<CashDrawerPage />} />
            <Route path="/users" element={<UsersPage />} />
            <Route path="/roles" element={<RolesPage />} />
            <Route path="/lookups" element={<LookupsPage />} />
            <Route path="/notifications" element={<NotificationsPage />} />
            <Route path="/license" element={<LicensePage />} />
            <Route path="/backup" element={<BackupPage />} />
          </Route>
        </Route>

        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </BrowserRouter>
  );
}
