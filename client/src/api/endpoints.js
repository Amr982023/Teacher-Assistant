import { api } from "./client";

export const authApi = {
  status: () => api.get("/auth/status").then((r) => r.data),
  register: (payload) =>
    api.post("/auth/register", payload).then((r) => r.data),
  login: (payload) => api.post("/auth/login", payload).then((r) => r.data),
  me: () => api.get("/auth/me").then((r) => r.data),
};

export const licenseApi = {
  status: () => api.get("/license/status").then((r) => r.data),
  activate: (serialKey) =>
    api.post("/license/activate", { serialKey }).then((r) => r.data),
};

// Add these to endpoints.js (alongside your existing exports).

export const deductionsApi = {
  // params: { from, to, page, pageSize } — any subset
  list: (params = {}) => api.get("/deductions", { params }).then((r) => r.data),
  create: (payload) => api.post("/deductions", payload).then((r) => r.data),
  remove: (id) => api.delete(`/deductions/${id}`).then((r) => r.data),
};

export const cashDrawerApi = {
  currentSession: () =>
    api.get("/cash-drawer/sessions/current").then((r) => r.data),
  openSession: (notes) =>
    api.post("/cash-drawer/sessions/open", { notes }).then((r) => r.data),
  closeSession: (id, countedCash, notes) =>
    api
      .post(`/cash-drawer/sessions/${id}/close`, { countedCash, notes })
      .then((r) => r.data),
  sessions: (page = 1, pageSize = 20) =>
    api.get("/cash-drawer/sessions", { params: { page, pageSize } }).then((r) => r.data),
  session: (id) => api.get(`/cash-drawer/sessions/${id}`).then((r) => r.data),
  summary: (params = {}) =>
    api.get("/cash-drawer/summary", { params }).then((r) => r.data),
  ledger: (params = {}) =>
    api.get("/cash-drawer/ledger", { params }).then((r) => r.data),
  addManual: (payload) =>
    api.post("/cash-drawer/manual", payload).then((r) => r.data),
};

// Extend your existing dashboardApi with the per-tab stats endpoints:
export const dashboardApi = {
  stats: () => api.get("/dashboard/stats").then((r) => r.data),
  students: () => api.get("/dashboard/students").then((r) => r.data),
  groups: () => api.get("/dashboard/groups").then((r) => r.data),
  sessions: () => api.get("/dashboard/sessions").then((r) => r.data),
  payments: () => api.get("/dashboard/payments").then((r) => r.data),
};

export const attendanceApi = {
  bySession: (sessionId) =>
    api.get(`/attendance/session/${sessionId}`).then((r) => r.data),
  markPresent: (sessionId, studentId) =>
    api
      .post(`/attendance/session/${sessionId}/mark/${studentId}`)
      .then((r) => r.data),
  markAbsent: (sessionId, studentId) =>
    api
      .post(`/attendance/session/${sessionId}/revert/${studentId}`)
      .then((r) => r.data),
  notifyAbsent: (sessionId, opts) =>
    api
      .post(`/attendance/session/${sessionId}/notify-absent`, null, {
        params: opts,
      })
      .then((r) => r.data),
  notifyPresent: (sessionId, opts) =>
    api
      .post(`/attendance/session/${sessionId}/notify-present`, null, {
        params: opts,
      })
      .then((r) => r.data),
};
export const rolesApi = {
  permissions: () => api.get("/roles/permissions").then((r) => r.data),
  list: () => api.get("/roles").then((r) => r.data),
  get: (id) => api.get(`/roles/${id}`).then((r) => r.data),
  create: (payload) => api.post("/roles", payload).then((r) => r.data),
  update: (id, payload) => api.put(`/roles/${id}`, payload).then((r) => r.data),
  remove: (id) => api.delete(`/roles/${id}`).then((r) => r.data),
};

export const usersApi = {
  list: () => api.get("/users").then((r) => r.data),
  get: (id) => api.get(`/users/${id}`).then((r) => r.data),
  create: (payload) => api.post("/users", payload).then((r) => r.data),
  update: (id, payload) => api.put(`/users/${id}`, payload).then((r) => r.data),
  assignRole: (id, roleId) =>
    api.put(`/users/${id}/role/${roleId}`).then((r) => r.data),
  setActive: (id, isActive) =>
    api.put(`/users/${id}/active/${isActive}`).then((r) => r.data),
  resetPassword: (id, newPassword) =>
    api.put(`/users/${id}/password`, { newPassword }).then((r) => r.data),
  remove: (id) => api.delete(`/users/${id}`).then((r) => r.data),
};

export const studentsApi = {
  list: (gradeId) =>
    api.get("/students", { params: { gradeId } }).then((r) => r.data),
  get: (id) => api.get(`/students/${id}`).then((r) => r.data),
  create: (payload) => api.post("/students", payload).then((r) => r.data),
  update: (id, payload) =>
    api.put(`/students/${id}`, payload).then((r) => r.data),
  remove: (id) => api.delete(`/students/${id}`).then((r) => r.data),
};

export const groupsApi = {
  // params: { gradeId, isActive, year, subjectId } — any subset
  list: (params = {}) => api.get("/groups", { params }).then((r) => r.data),
  get: (id) => api.get(`/groups/${id}`).then((r) => r.data),
  withSessions: (id) => api.get(`/groups/${id}/sessions`).then((r) => r.data),
  students: (id) => api.get(`/groups/${id}/students`).then((r) => r.data),
  create: (payload) => api.post("/groups", payload).then((r) => r.data),
  update: (id, payload) =>
    api.put(`/groups/${id}`, payload).then((r) => r.data),
  remove: (id) => api.delete(`/groups/${id}`).then((r) => r.data),
  activate: (id) => api.put(`/groups/${id}/activate`).then((r) => r.data),
  deactivate: (id) => api.put(`/groups/${id}/deactivate`).then((r) => r.data),
  // enrollOpts: { discountPct, isScholarship, scholarshipReason }
  enroll: (id, studentId, enrollOpts = {}) =>
    api
      .post(`/groups/${id}/enroll/${studentId}`, {
        discountPct: enrollOpts.discountPct ?? 0,
        isScholarship: enrollOpts.isScholarship ?? false,
        scholarshipReason: enrollOpts.scholarshipReason ?? null,
      })
      .then((r) => r.data),
  unenroll: (id, studentId) =>
    api.delete(`/groups/${id}/enroll/${studentId}`).then((r) => r.data),
};

export const groupSchedulesApi = {
  byGroup: (groupId) =>
    api.get(`/group-schedules/by-group/${groupId}`).then((r) => r.data),
  create: (payload) =>
    api.post("/group-schedules", payload).then((r) => r.data),
  remove: (id) => api.delete(`/group-schedules/${id}`).then((r) => r.data),
};

export const sessionsApi = {
  list: () => api.get("/sessions").then((r) => r.data),
  upcoming: (from) =>
    api.get("/sessions/upcoming", { params: { from } }).then((r) => r.data),
  get: (id) => api.get(`/sessions/${id}`).then((r) => r.data),
  create: (payload) => api.post("/sessions", payload).then((r) => r.data),
  cancelNotify: (id, opts) =>
    api
      .post(`/sessions/${id}/cancel-notify`, null, { params: opts })
      .then((r) => r.data),
  remove: (id) => api.delete(`/sessions/${id}`).then((r) => r.data),
};

export const examsApi = {
  list: (params = {}) => api.get("/exams", { params }).then((r) => r.data),
  years: () => api.get("/exams/years").then((r) => r.data),
  get: (id) => api.get(`/exams/${id}`).then((r) => r.data),

  // was missing — ExamsPage.jsx calls this in openResults()
  ranking: (id) => api.get(`/exams/${id}/ranking`).then((r) => r.data),

  create: (payload) => api.post("/exams", payload).then((r) => r.data),
  remove: (id) => api.delete(`/exams/${id}`).then((r) => r.data),
};
export const examResultsApi = {
  get: (id) => api.get(`/exam-results/${id}`).then((r) => r.data),

  byExam: (examId) =>
    api.get(`/exam-results/by-exam/${examId}`).then((r) => r.data),

  byStudent: (studentId) =>
    api.get(`/exam-results/by-student/${studentId}`).then((r) => r.data),

  // was missing — ExamsPage.jsx calls this in loadOverallRanking() for the "Overall ranking" tab
  overallRanking: (params = {}) =>
    api.get("/exam-results/ranking/overall", { params }).then((r) => r.data),

  create: (payload) => api.post("/exam-results", payload).then((r) => r.data),

  update: (id, payload) =>
    api.put(`/exam-results/${id}`, payload).then((r) => r.data),

  publishNotify: (id, opts) =>
    api
      .post(`/exam-results/${id}/publish-notify`, null, { params: opts })
      .then((r) => r.data),

  notifyExam: (examId, opts) =>
    api
      .post(`/exam-results/notify-exam/${examId}`, null, { params: opts })
      .then((r) => r.data),

  remove: (id) => api.delete(`/exam-results/${id}`).then((r) => r.data),
};
export const paymentsApi = {
  get: (id) => api.get(`/payments/${id}`).then((r) => r.data),
  getAll: () => api.get("/payments").then((r) => r.data),
  byStudent: (studentId) =>
    api.get(`/payments/by-student/${studentId}`).then((r) => r.data),
  // returns { studentId, groupId, year, month, sessionFees, discountPct, isScholarship, dueAmount, paidAmount, balance }
  due: (studentId, groupId, year, month) =>
    api
      .get("/payments/due", { params: { studentId, groupId, year, month } })
      .then((r) => r.data),
  // params: { year, month, groupId, onlyActiveGroups } — any subset
  outstanding: (params = {}) =>
    api.get("/payments/outstanding", { params }).then((r) => r.data),
  create: (payload) => api.post("/payments", payload).then((r) => r.data),
  settle: (id, payload) =>
    api.post(`/payments/${id}/settle`, payload).then((r) => r.data),
  notify: (id, opts) =>
    api
      .post(`/payments/${id}/notify`, null, { params: opts })
      .then((r) => r.data),
  remove: (id) => api.delete(`/payments/${id}`).then((r) => r.data),
};

export const lookupsApi = {
  grades: () => api.get("/lookups/grades").then((r) => r.data),
  createGrade: (name) =>
    api.post("/lookups/grades", { name }).then((r) => r.data),
  removeGrade: (id) => api.delete(`/lookups/grades/${id}`).then((r) => r.data),

  subjects: () => api.get("/lookups/subjects").then((r) => r.data),
  createSubject: (name) =>
    api.post("/lookups/subjects", { name }).then((r) => r.data),
  removeSubject: (id) =>
    api.delete(`/lookups/subjects/${id}`).then((r) => r.data),

  subjectGradeHandlers: () =>
    api.get("/lookups/subject-grade-handlers").then((r) => r.data),
  createSubjectGradeHandler: (payload) =>
    api.post("/lookups/subject-grade-handlers", payload).then((r) => r.data),
  removeSubjectGradeHandler: (id) =>
    api.delete(`/lookups/subject-grade-handlers/${id}`).then((r) => r.data),

  messageTypes: () => api.get("/lookups/message-types").then((r) => r.data),
  createMessageType: (name) =>
    api.post("/lookups/message-types", { name }).then((r) => r.data),
  removeMessageType: (id) =>
    api.delete(`/lookups/message-types/${id}`).then((r) => r.data),

  sessionStatuses: () =>
    api.get("/lookups/session-statuses").then((r) => r.data),
  createSessionStatus: (name) =>
    api.post("/lookups/session-statuses", { name }).then((r) => r.data),
  removeSessionStatus: (id) =>
    api.delete(`/lookups/session-statuses/${id}`).then((r) => r.data),

  examStatuses: () => api.get("/lookups/exam-statuses").then((r) => r.data),
  createExamStatus: (name) =>
    api.post("/lookups/exam-statuses", { name }).then((r) => r.data),
  removeExamStatus: (id) =>
    api.delete(`/lookups/exam-statuses/${id}`).then((r) => r.data),

  paymentMethods: (onlyActive = false) =>
    api
      .get("/lookups/payment-methods", { params: { onlyActive } })
      .then((r) => r.data),
  createPaymentMethod: (payload) =>
    api.post("/lookups/payment-methods", payload).then((r) => r.data),
  updatePaymentMethod: (id, payload) =>
    api.put(`/lookups/payment-methods/${id}`, payload).then((r) => r.data),

  paymentSettings: () =>
    api.get("/lookups/payment-settings").then((r) => r.data),
  updatePaymentSettings: (dueDays) =>
    api.put("/lookups/payment-settings", { dueDays }).then((r) => r.data),
};

export const notificationsApi = {
  logs: (page = 1, pageSize = 20) =>
    api
      .get("/notifications/logs", { params: { page, pageSize } })
      .then((r) => r.data),
  digestSettings: () =>
    api.get("/notifications/digest-settings").then((r) => r.data),
  updateDigestSettings: (payload) =>
    api.put("/notifications/digest-settings", payload).then((r) => r.data),
  sendDigestsNow: (payload) =>
    api.post("/notifications/digests/send-now", payload).then((r) => r.data),
  settings: () => api.get("/notifications/settings").then((r) => r.data),
  updateSetting: (key, enabled) =>
    api.put(`/notifications/settings/${key}`, { enabled }).then((r) => r.data),
  send: (payload) =>
    api.post("/notifications/send", payload).then((r) => r.data),
};

export const backupApi = {
  list: () => api.get("/backup").then((r) => r.data),
  runNow: () => api.post("/backup/run").then((r) => r.data),
};
