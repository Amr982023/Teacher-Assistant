using System.Collections.Generic;

namespace Domain.Common.Roles
{
    /// <summary>
    /// Bitwise permission catalogue. Each permission occupies a single bit in a
    /// 64-bit mask (stored as a signed BIGINT / long in SQL Server, and as a
    /// string-encoded number on the legacy User.Permission column for backward
    /// compatibility with existing WinForms Presentation code).
    ///
    /// To add a new permission: append a new "1L &lt;&lt; N" constant using the next
    /// free bit (never reuse or renumber existing bits — that would silently
    /// change what existing roles are allowed to do) and add a matching
    /// PermissionInfo entry to `All` so it shows up in the role-builder checklist.
    /// </summary>
    public static class Permissions
    {
        // ---------- Dashboard ----------
        public const long ViewDashboard = 1L << 0;

        // ---------- Students ----------
        public const long ViewStudents = 1L << 1;
        public const long ManageStudents = 1L << 2;

        // ---------- Groups & Scheduling ----------
        public const long ViewGroups = 1L << 3;
        public const long ManageGroups = 1L << 4;
        public const long ManageSessions = 1L << 5;

        // ---------- Exams ----------
        public const long ViewExams = 1L << 6;
        public const long ManageExams = 1L << 7;
        public const long ManageExamResults = 1L << 8;

        // ---------- Payments ----------
        public const long ViewPayments = 1L << 9;
        public const long ManagePayments = 1L << 10;

        // ---------- Users & Roles ----------
        public const long ViewUsers = 1L << 11;
        public const long ManageUsers = 1L << 12;
        public const long ViewRoles = 1L << 13;
        public const long ManageRoles = 1L << 14;

        // ---------- Lookups (Grades/Subjects/Statuses/MessageTypes) ----------
        public const long ViewLookups = 1L << 15;
        public const long ManageLookups = 1L << 16;

        // ---------- Messaging / Notifications ----------
        public const long ViewNotifications = 1L << 17;
        public const long SendNotifications = 1L << 18;
        public const long ManageNotificationSettings = 1L << 19;

        // ---------- System administration ----------
        public const long ManageBackup = 1L << 20;
        public const long ManageLicense = 1L << 21;

        // ---------- Attendance ----------
        public const long ViewAttendance = 1L << 22;
        public const long ManageAttendance = 1L << 23;

        // ---------- Deductions ----------
        public const long ViewDeductions = 1L << 24;
        public const long ManageDeductions = 1L << 25;

        // ---------- Cash Drawer ----------
        public const long ViewCashDrawer = 1L << 26;
        public const long ManageCashDrawer = 1L << 27;

        /// <summary>Full-access mask used for the very first (Admin) account.</summary>
        public const long FullAccess = ~0L;

        public static readonly IReadOnlyList<PermissionInfo> All = new List<PermissionInfo>
        {
            new(ViewDashboard,               "dashboard.view",            "View Dashboard",            "Dashboard"),
            new(ViewStudents,                "students.view",             "View Students",             "Students"),
            new(ManageStudents,              "students.manage",           "Create / Edit / Delete Students", "Students"),
            new(ViewGroups,                  "groups.view",               "View Groups & Schedules",   "Groups"),
            new(ManageGroups,                "groups.manage",             "Create / Edit / Delete Groups", "Groups"),
            new(ManageSessions,              "sessions.manage",           "Manage Class Sessions & Attendance", "Groups"),
            new(ViewExams,                   "exams.view",                "View Exams",                "Exams"),
            new(ManageExams,                 "exams.manage",              "Create / Edit / Delete Exams", "Exams"),
            new(ManageExamResults,           "exams.results",             "Enter / Publish Exam Results", "Exams"),
            new(ViewPayments,                "payments.view",             "View Payments",             "Payments"),
            new(ManagePayments,              "payments.manage",           "Record / Edit Payments",    "Payments"),
            new(ViewUsers,                   "users.view",                "View Users",                "Administration"),
            new(ManageUsers,                 "users.manage",              "Create / Edit / Delete Users", "Administration"),
            new(ViewRoles,                   "roles.view",                "View Roles",                "Administration"),
            new(ManageRoles,                 "roles.manage",              "Create / Edit Custom Roles & Permissions", "Administration"),
            new(ViewLookups,                 "lookups.view",              "View Lookups (Grades, Subjects, Statuses)", "Lookups"),
            new(ManageLookups,               "lookups.manage",            "Manage Lookups (Grades, Subjects, Statuses)", "Lookups"),
            new(ViewNotifications,           "notifications.view",        "View Notification Logs",    "Notifications"),
            new(SendNotifications,           "notifications.send",       "Send Notifications (Email / WhatsApp)", "Notifications"),
            new(ManageNotificationSettings,  "notifications.settings",    "Manage Notification Settings", "Notifications"),
            new(ManageBackup,                "system.backup",             "Manage Database Backups",   "System"),
            new(ManageLicense,               "system.license",           "Manage License Activation", "System"),
            new(ViewAttendance,              "attendance.view",           "View Attendance",           "Groups"),
            new(ManageAttendance,            "attendance.manage",         "Mark / Revert Attendance & Notify Parents", "Groups"),
            new(ViewDeductions,              "deductions.view",           "View Deductions",           "Deductions"),
            new(ManageDeductions,            "deductions.manage",         "Create / Delete Deductions", "Deductions"),
            new(ViewCashDrawer,              "cashdrawer.view",           "View Cash Drawer",          "Cash Drawer"),
            new(ManageCashDrawer,            "cashdrawer.manage",         "Add Manual Cash Entries",   "Cash Drawer"),
        };

        public static bool Has(long mask, long permission) => (mask & permission) == permission;
    }

    public sealed record PermissionInfo(long Value, string Key, string DisplayName, string Group);
}