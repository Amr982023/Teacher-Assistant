// Mirrors Domain/Common/Roles/Permissions.cs on the backend.
// Keep these two files in sync whenever a new permission bit is added.
export const PERMISSIONS = {
  ViewDashboard: 1 << 0,

  ViewStudents: 1 << 1,
  ManageStudents: 1 << 2,

  ViewGroups: 1 << 3,
  ManageGroups: 1 << 4,
  ManageSessions: 1 << 5,

  ViewExams: 1 << 6,
  ManageExams: 1 << 7,
  ManageExamResults: 1 << 8,

  ViewPayments: 1 << 9,
  ManagePayments: 1 << 10,

  ViewUsers: 1 << 11,
  ManageUsers: 1 << 12,
  ViewRoles: 1 << 13,
  ManageRoles: 1 << 14,

  ViewLookups: 1 << 15,
  ManageLookups: 1 << 16,

  ViewNotifications: 1 << 17,
  SendNotifications: 1 << 18,
  ManageNotificationSettings: 1 << 19,

  ManageBackup: 1 << 20,
  ManageLicense: 1 << 21,

  ViewAttendance: 1 << 22,
  ManageAttendance: 1 << 23,

  ViewDeductions: 1 << 24,
  ManageDeductions: 1 << 25,

  ViewCashDrawer: 1 << 26,
  ManageCashDrawer: 1 << 27,
};

/** @param {number|string} mask @param {number} permission */
export function hasPermission(mask, permission) {
  const m = typeof mask === "string" ? Number(mask) : mask;
  return (m & permission) === permission;
}
