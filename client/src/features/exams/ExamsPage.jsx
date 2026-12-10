import { useEffect, useState } from "react";
import {
  Plus,
  Trash2,
  ListChecks,
  Send,
  Mail,
  MessageCircle,
  RotateCcw,
  Pencil,
  Trophy,
  Search,
} from "lucide-react";
import {
  examsApi,
  examResultsApi,
  groupsApi,
  lookupsApi,
} from "../../api/endpoints";
import { apiErrorMessage } from "../../api/client";
import DataTable from "../../components/ui/DataTable";
import Modal from "../../components/ui/Modal";
import PageHeader from "../../components/ui/PageHeader";
import Button from "../../components/ui/Button";
import { Input, Select, Badge } from "../../components/ui/primitives";
import PermissionGate from "../../components/ui/PermissionGate";
import { PERMISSIONS } from "../../lib/permissions";

const EMPTY_EXAM_FORM = {
  groupId: "",
  name: "",
  fullMark: 100,
  passPercentage: 50,
  examDate: "",
};
const EMPTY_RESULT_FORM = {
  studentId: "",
  statusId: "",
  resultScore: "",
  exceptFullMark: false,
};
const PAGE_SIZE = 10;

// Searchable student picker, scoped to whatever list of students it's given
// (used here with the exam's own group roster instead of the global student list).
function StudentCombobox({ students, value, onChange, disabled }) {
  const [query, setQuery] = useState("");
  const [open, setOpen] = useState(false);
  const selected = students.find((s) => String(s.id) === String(value));
  const filtered = students.filter((s) =>
    s.fullName.toLowerCase().includes(query.toLowerCase()),
  );

  return (
    <div className="relative">
      <Input
        label="Student"
        value={open ? query : selected?.fullName || ""}
        disabled={disabled}
        onFocus={() => {
          setOpen(true);
          setQuery("");
        }}
        onChange={(e) => setQuery(e.target.value)}
        onBlur={() => setTimeout(() => setOpen(false), 150)}
        placeholder={
          disabled
            ? ""
            : students.length
              ? "Search student…"
              : "No students enrolled in this group"
        }
      />
      {open && !disabled && (
        <div className="absolute z-10 mt-1 w-full max-h-48 overflow-y-auto glass-panel border border-black/5 dark:border-white/10 rounded-lg">
          {filtered.length === 0 && (
            <div className="p-2 text-sm text-[color:var(--text-muted)]">
              No matches
            </div>
          )}
          {filtered.map((s) => (
            <div
              key={s.id}
              className="p-2 text-sm cursor-pointer hover:bg-black/5 dark:hover:bg-white/10"
              onMouseDown={() => {
                onChange(String(s.id));
                setOpen(false);
              }}
            >
              {s.fullName}
            </div>
          ))}
        </div>
      )}
    </div>
  );
}

export default function ExamsPage() {
  const [tab, setTab] = useState("exams"); // 'exams' | 'ranking'

  const [exams, setExams] = useState([]);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [groups, setGroups] = useState([]);
  const [years, setYears] = useState([]);
  const [statuses, setStatuses] = useState([]);
  const [loading, setLoading] = useState(true);

  const [filterGroupId, setFilterGroupId] = useState("");
  const [filterYear, setFilterYear] = useState("");

  const [modalOpen, setModalOpen] = useState(false);
  const [form, setForm] = useState(EMPTY_EXAM_FORM);
  const [error, setError] = useState("");
  const [groupSearch, setGroupSearch] = useState("");
  const [groupDropdownOpen, setGroupDropdownOpen] = useState(false);
  const filteredGroups = groups.filter((group) => {
    const query = groupSearch.trim().toLowerCase();
    return (
      !query ||
      [
        group.name,
        group.subjectGrade?.subject?.name,
        group.subjectGrade?.grade?.name,
      ]
        .filter(Boolean)
        .some((value) => value.toLowerCase().includes(query))
    );
  });

  function selectExamGroup(group) {
    setForm({ ...form, groupId: String(group.id) });
    setGroupSearch(group.name);
    setGroupDropdownOpen(false);
  }

  const [resultsOpen, setResultsOpen] = useState(null); // exam row
  const [examResults, setExamResults] = useState([]);
  const [ranking, setRanking] = useState([]);
  const [eligibleStudents, setEligibleStudents] = useState([]); // roster of resultsOpen's group only
  const [resultForm, setResultForm] = useState(EMPTY_RESULT_FORM);
  const [editingResultId, setEditingResultId] = useState(null);

  // per-row / per-exam notify in-flight tracking
  const [notifyingResult, setNotifyingResult] = useState(null); // `${resultId}-${channel}` while in flight
  const [notifyingAll, setNotifyingAll] = useState(null); // 'email' | 'whatsapp' | null

  // overall ranking tab
  const [rankGroupId, setRankGroupId] = useState("");
  const [rankExamId, setRankExamId] = useState("");
  const [rankYear, setRankYear] = useState("");
  const [overallRanking, setOverallRanking] = useState([]);
  const [rankingLoading, setRankingLoading] = useState(false);

  function loadStaticData() {
    Promise.all([
      groupsApi.list(),
      lookupsApi.examStatuses(),
      examsApi.years(),
    ]).then(([g, st, y]) => {
      setGroups(g);
      setStatuses(st);
      setYears(y);
    });
  }

  function loadExams(targetPage = page) {
    setLoading(true);
    examsApi
      .list({
        groupId: filterGroupId || undefined,
        year: filterYear || undefined,
        page: targetPage,
        pageSize: PAGE_SIZE,
      })
      .then((res) => {
        setExams(res.items);
        setTotalCount(res.totalCount);
        setPage(targetPage);
      })
      .finally(() => setLoading(false));
  }

  useEffect(() => {
    loadStaticData();
  }, []);
  useEffect(() => {
    loadExams(1);
  }, [filterGroupId, filterYear]);

  function resetFilters() {
    setFilterGroupId("");
    setFilterYear("");
  }

  async function handleSubmit(e) {
    e.preventDefault();
    setError("");
    if (!form.groupId) {
      setError("Select a group from the list.");
      return;
    }

    try {
      await examsApi.create({
        groupId: Number(form.groupId),
        name: form.name,
        fullMark: Number(form.fullMark),
        passPercentage: Number(form.passPercentage),
        examDate: new Date(form.examDate).toISOString(),
      });
      setModalOpen(false);
      setForm(EMPTY_EXAM_FORM);
      loadExams(1);
      examsApi.years().then(setYears);
    } catch (err) {
      setError(apiErrorMessage(err));
    }
  }

  async function handleDelete(id) {
    if (!confirm("Delete this exam?")) return;
    try {
      await examsApi.remove(id);
      loadExams(page);
    } catch (err) {
      alert(apiErrorMessage(err));
    }
  }

  async function openResults(exam) {
    setResultsOpen(exam);
    setResultForm(EMPTY_RESULT_FORM);
    setEditingResultId(null);
    setEligibleStudents([]);
    const [results, rank, enrolled] = await Promise.all([
      examResultsApi.byExam(exam.id),
      examsApi.ranking(exam.id),
      groupsApi.students(exam.groupId),
    ]);
    setExamResults(results);
    setRanking(rank);
    // GetByGroupAsync returns raw StudentGroupAggregation entities — student info is nested
    setEligibleStudents(
      enrolled.map((e) => ({
        id: e.student?.id ?? e.studentId,
        fullName:
          e.student?.fullName ??
          `${e.student?.firstName ?? ""} ${e.student?.lastName ?? ""}`.trim(),
      })),
    );
  }

  // Students who already have a PASSING result for this exam can't be picked again
  // via "Add" — only a failed attempt is eligible for a fresh result (Retake covers that).
  const passedStudentIds = new Set(
    examResults.filter((r) => r.isPassed).map((r) => String(r.studentId)),
  );
  const addableStudents = eligibleStudents.filter(
    (s) => !passedStudentIds.has(String(s.id)),
  );

  function startRetake(studentId) {
    setEditingResultId(null);
    setResultForm({
      studentId: String(studentId),
      statusId: "",
      resultScore: "",
      exceptFullMark: false,
    });
  }

  function startEdit(result) {
    setEditingResultId(result.id);
    setResultForm({
      studentId: String(result.studentId),
      statusId: String(result.statusId),
      resultScore: String(result.result),
      exceptFullMark: result.exceptFullMark,
    });
  }

  async function refreshExamResults() {
    const [results, rank] = await Promise.all([
      examResultsApi.byExam(resultsOpen.id),
      examsApi.ranking(resultsOpen.id),
    ]);
    setExamResults(results);
    setRanking(rank);
  }

  async function handleSaveResult() {
    try {
      if (editingResultId) {
        await examResultsApi.update(editingResultId, {
          statusId: Number(resultForm.statusId),
          resultScore: Number(resultForm.resultScore),
          exceptFullMark: resultForm.exceptFullMark,
        });
      } else {
        const created = await examResultsApi.create({
          examId: resultsOpen.id,
          studentId: Number(resultForm.studentId),
          statusId: Number(resultForm.statusId),
          resultScore: Number(resultForm.resultScore),
          exceptFullMark: resultForm.exceptFullMark,
        });
        await examResultsApi.publishNotify(created.id, {
          sendEmail: true,
          sendWhatsApp: false,
        });
      }
      setResultForm(EMPTY_RESULT_FORM);
      setEditingResultId(null);
      await refreshExamResults();
    } catch (err) {
      alert(apiErrorMessage(err));
    }
  }

  async function notifyOne(resultId, channel) {
    const key = `${resultId}-${channel}`;
    setNotifyingResult(key);
    try {
      await examResultsApi.publishNotify(resultId, {
        sendEmail: channel === "email",
        sendWhatsApp: channel === "whatsapp",
      });
    } catch (err) {
      alert(apiErrorMessage(err));
    } finally {
      setNotifyingResult(null);
    }
  }

  async function notifyAll(channel) {
    setNotifyingAll(channel);
    try {
      const res = await examResultsApi.notifyExam(resultsOpen.id, {
        sendEmail: channel === "email",
        sendWhatsApp: channel === "whatsapp",
      });
      alert(`Notified ${res.notified} student(s) via ${channel}.`);
    } catch (err) {
      alert(apiErrorMessage(err));
    } finally {
      setNotifyingAll(null);
    }
  }

  function loadOverallRanking() {
    setRankingLoading(true);
    examResultsApi
      .overallRanking({
        groupId: rankGroupId || undefined,
        examId: rankExamId || undefined,
        year: rankYear || undefined,
      })
      .then(setOverallRanking)
      .finally(() => setRankingLoading(false));
  }

  useEffect(() => {
    if (tab === "ranking") loadOverallRanking();
  }, [tab, rankGroupId, rankExamId, rankYear]);

  function resetRankingFilters() {
    setRankGroupId("");
    setRankExamId("");
    setRankYear("");
  }

  const totalPages = Math.max(1, Math.ceil(totalCount / PAGE_SIZE));

  const columns = [
    { key: "name", header: "Exam" },
    { key: "group", header: "Group", render: (r) => r.groupName || "—" },
    { key: "fullMark", header: "Full mark" },
    {
      key: "passPercentage",
      header: "Pass %",
      render: (r) => `${r.passPercentage}%`,
    },
    {
      key: "examDate",
      header: "Date",
      render: (r) => new Date(r.examDate).toLocaleDateString(),
    },
  ];

  const rankingColumns = [
    { key: "rank", header: "#", render: (r) => `#${r.rank}` },
    { key: "studentName", header: "Student" },
    { key: "groupName", header: "Group", render: (r) => r.groupName || "—" },
    {
      key: "averageScorePercent",
      header: "Average",
      render: (r) => `${r.averageScorePercent}%`,
    },
    { key: "examsCounted", header: "Exams counted" },
    {
      key: "passCount",
      header: "Passed",
      render: (r) => `${r.passCount}/${r.examsCounted}`,
    },
  ];

  return (
    <div>
      <PageHeader
        title="Exams"
        subtitle="Schedule exams, track results, and rank students."
        actions={
          tab === "exams" && (
            <PermissionGate permission={PERMISSIONS.ManageExams}>
              <Button
                icon={Plus}
                onClick={() => {
                  setForm(EMPTY_EXAM_FORM);
                  setGroupSearch("");
                  setGroupDropdownOpen(false);
                  setError("");
                  setModalOpen(true);
                }}
              >
                Add exam
              </Button>
            </PermissionGate>
          )
        }
      />

      <div className="flex gap-2 mb-4">
        <button
          onClick={() => setTab("exams")}
          className={`px-4 py-2 rounded-lg text-sm ${tab === "exams" ? "bg-black/10 dark:bg-white/10 font-medium" : "hover:bg-black/5 dark:hover:bg-white/10"}`}
        >
          Exams
        </button>
        <button
          onClick={() => setTab("ranking")}
          className={`px-4 py-2 rounded-lg text-sm flex items-center gap-1 ${tab === "ranking" ? "bg-black/10 dark:bg-white/10 font-medium" : "hover:bg-black/5 dark:hover:bg-white/10"}`}
        >
          <Trophy size={14} /> Overall ranking
        </button>
      </div>

      {tab === "exams" && (
        <>
          <div className="glass-panel p-3 mb-3 flex flex-wrap items-end gap-3">
            <Select
              label="Group"
              value={filterGroupId}
              onChange={(e) => setFilterGroupId(e.target.value)}
            >
              <option value="">All groups</option>
              {(groups || []).map((g) => (
                <option key={g.id} value={g.id}>
                  {g.name}
                </option>
              ))}
            </Select>
            <Select
              label="Year"
              value={filterYear}
              onChange={(e) => setFilterYear(e.target.value)}
            >
              <option value="">All years</option>
              {(years || []).map((y) => (
                <option key={y} value={y}>
                  {y}
                </option>
              ))}
            </Select>
            <Button variant="ghost" onClick={resetFilters}>
              Reset filters
            </Button>
          </div>

          <div className="glass-panel p-2">
            <DataTable
              columns={columns}
              rows={exams}
              loading={loading}
              emptyLabel="No exams scheduled yet."
              actions={(row) => (
                <div className="flex items-center justify-end gap-1">
                  <PermissionGate permission={PERMISSIONS.ManageExamResults}>
                    <button
                      onClick={() => openResults(row)}
                      className="p-2 rounded-lg hover:bg-black/5 dark:hover:bg-white/10"
                      title="Manage results"
                    >
                      <ListChecks size={15} />
                    </button>
                  </PermissionGate>
                  <PermissionGate permission={PERMISSIONS.ManageExams}>
                    <button
                      onClick={() => handleDelete(row.id)}
                      className="p-2 rounded-lg hover:bg-red-500/10 text-red-500"
                    >
                      <Trash2 size={15} />
                    </button>
                  </PermissionGate>
                </div>
              )}
            />
          </div>

          {totalPages > 1 && (
            <div className="flex items-center justify-center gap-3 mt-3 text-sm">
              <Button
                variant="ghost"
                disabled={page <= 1}
                onClick={() => loadExams(page - 1)}
              >
                Previous
              </Button>
              <span>
                Page {page} of {totalPages}
              </span>
              <Button
                variant="ghost"
                disabled={page >= totalPages}
                onClick={() => loadExams(page + 1)}
              >
                Next
              </Button>
            </div>
          )}
        </>
      )}

      {tab === "ranking" && (
        <>
          <div className="glass-panel p-3 mb-3 flex flex-wrap items-end gap-3">
            <Select
              label="Group"
              value={rankGroupId}
              onChange={(e) => setRankGroupId(e.target.value)}
            >
              <option value="">All groups</option>
              {(groups || []).map((g) => (
                <option key={g.id} value={g.id}>
                  {g.name}
                </option>
              ))}
            </Select>
            <Select
              label="Exam"
              value={rankExamId}
              onChange={(e) => setRankExamId(e.target.value)}
            >
              <option value="">All exams</option>
              {(exams || []).map((e) => (
                <option key={e.id} value={e.id}>
                  {e.name}
                </option>
              ))}
            </Select>
            <Select
              label="Year"
              value={rankYear}
              onChange={(e) => setRankYear(e.target.value)}
            >
              <option value="">All years</option>
              {(years || []).map((y) => (
                <option key={y} value={y}>
                  {y}
                </option>
              ))}
            </Select>
            <Button variant="ghost" onClick={resetRankingFilters}>
              Reset filters
            </Button>
          </div>
          <p className="text-xs text-[color:var(--text-muted)] mb-2">
            Averages use each student's best attempt per exam — retakes don't
            get counted twice.
          </p>
          <div className="glass-panel p-2">
            <DataTable
              columns={rankingColumns}
              rows={overallRanking}
              loading={rankingLoading}
              emptyLabel="No results match these filters."
            />
          </div>
        </>
      )}

      {/* Add exam modal */}
      <Modal
        open={modalOpen}
        onClose={() => setModalOpen(false)}
        title="Add exam"
      >
        <form onSubmit={handleSubmit} className="flex flex-col gap-3">
          <div className="relative">
            <div className="relative">
              <Search
                size={14}
                className="absolute left-3 top-1/2 -translate-y-1/2 text-[color:var(--text-muted)]"
              />
              <Input
                label="Group"
                className="pl-8"
                placeholder="Search groups..."
                value={groupSearch}
                onChange={(e) => {
                  setGroupSearch(e.target.value);
                  setForm({ ...form, groupId: "" });
                  setGroupDropdownOpen(true);
                }}
                onFocus={() => setGroupDropdownOpen(true)}
                onBlur={() =>
                  setTimeout(() => setGroupDropdownOpen(false), 150)
                }
                required
              />
            </div>
            {groupDropdownOpen && (
              <div
                className="absolute z-10 mt-1 w-full max-h-48 overflow-y-auto glass-panel rounded-xl shadow-lg"
                style={{ backgroundColor: "rgb(var(--surface))" }}
              >
                {filteredGroups.length === 0 ? (
                  <p className="text-sm text-[color:var(--text-muted)] px-3 py-2">
                    No matching groups.
                  </p>
                ) : (
                  filteredGroups.map((group) => (
                    <button
                      type="button"
                      key={group.id}
                      onMouseDown={(e) => e.preventDefault()}
                      onClick={() => selectExamGroup(group)}
                      className="w-full text-left px-3 py-2 text-sm hover:bg-black/5 dark:hover:bg-white/10"
                    >
                      <span className="block">{group.name}</span>
                      {(group.subjectGrade?.subject?.name ||
                        group.subjectGrade?.grade?.name) && (
                        <span className="block text-xs text-[color:var(--text-muted)]">
                          {[
                            group.subjectGrade?.subject?.name,
                            group.subjectGrade?.grade?.name,
                          ]
                            .filter(Boolean)
                            .join(" — ")}
                        </span>
                      )}
                    </button>
                  ))
                )}
              </div>
            )}
          </div>
          <Input
            label="Exam name"
            value={form.name}
            onChange={(e) => setForm({ ...form, name: e.target.value })}
            required
          />
          <div className="grid grid-cols-3 gap-3">
            <Input
              label="Full mark"
              type="number"
              min={1}
              value={form.fullMark}
              onChange={(e) => setForm({ ...form, fullMark: e.target.value })}
              required
            />
            <Input
              label="Pass %"
              type="number"
              min={1}
              max={100}
              value={form.passPercentage}
              onChange={(e) =>
                setForm({ ...form, passPercentage: e.target.value })
              }
              required
            />
            <Input
              label="Exam date"
              type="date"
              value={form.examDate}
              onChange={(e) => setForm({ ...form, examDate: e.target.value })}
              required
            />
          </div>
          {error && <p className="text-sm text-red-500">{error}</p>}
          <div className="flex justify-end gap-2 mt-2">
            <Button
              type="button"
              variant="ghost"
              onClick={() => setModalOpen(false)}
            >
              Cancel
            </Button>
            <Button type="submit">Add exam</Button>
          </div>
        </form>
      </Modal>

      {/* Results / ranking modal for a specific exam */}
      <Modal
        open={!!resultsOpen}
        onClose={() => setResultsOpen(null)}
        title={`Results — ${resultsOpen?.name}`}
        width="max-w-2xl"
      >
        <div className="flex flex-col gap-4">
          <div className="flex items-center justify-between">
            <p className="text-xs text-[color:var(--text-muted)]">
              Pass mark:{" "}
              {resultsOpen &&
                Math.ceil(
                  (resultsOpen.fullMark * resultsOpen.passPercentage) / 100,
                )}
              /{resultsOpen?.fullMark} ({resultsOpen?.passPercentage}%)
            </p>
            <div className="flex gap-1">
              <Button
                size="sm"
                icon={Mail}
                variant="ghost"
                disabled={notifyingAll !== null}
                onClick={() => notifyAll("email")}
              >
                {notifyingAll === "email" ? "Sending…" : "Notify all (email)"}
              </Button>
              <Button
                size="sm"
                icon={MessageCircle}
                variant="ghost"
                disabled={notifyingAll !== null}
                onClick={() => notifyAll("whatsapp")}
              >
                {notifyingAll === "whatsapp"
                  ? "Sending…"
                  : "Notify all (WhatsApp)"}
              </Button>
            </div>
          </div>

          <div className="max-h-64 overflow-y-auto border border-black/5 dark:border-white/10 rounded-lg">
            <table className="w-full text-sm">
              <thead className="text-xs text-[color:var(--text-muted)]">
                <tr>
                  <th className="text-left p-2">Student</th>
                  <th className="text-left p-2">Score</th>
                  <th className="text-left p-2">Attempt</th>
                  <th className="text-left p-2">Result</th>
                  <th className="text-right p-2">Actions</th>
                </tr>
              </thead>
              <tbody>
                {(examResults || []).map((r) => (
                  <tr
                    key={r.id}
                    className="border-t border-black/5 dark:border-white/10"
                  >
                    <td className="p-2">{r.studentName}</td>
                    <td className="p-2">
                      {r.result}/{r.fullMark}
                    </td>
                    <td className="p-2">#{r.attemptNumber}</td>
                    <td className="p-2">
                      <Badge color={r.isPassed ? "green" : "red"}>
                        {r.isPassed ? "Pass" : "Fail"}
                      </Badge>
                    </td>
                    <td className="p-2">
                      <div className="flex items-center justify-end gap-1">
                        <button
                          title="Edit"
                          onClick={() => startEdit(r)}
                          className="p-1.5 rounded-lg hover:bg-black/5 dark:hover:bg-white/10"
                        >
                          <Pencil size={13} />
                        </button>
                        {!r.isPassed && (
                          <button
                            title="Retake"
                            onClick={() => startRetake(r.studentId)}
                            className="p-1.5 rounded-lg hover:bg-black/5 dark:hover:bg-white/10"
                          >
                            <RotateCcw size={13} />
                          </button>
                        )}
                        <button
                          title="Email"
                          disabled={notifyingResult === `${r.id}-email`}
                          onClick={() => notifyOne(r.id, "email")}
                          className="p-1.5 rounded-lg hover:bg-black/5 dark:hover:bg-white/10 disabled:opacity-40"
                        >
                          <Mail size={13} />
                        </button>
                        <button
                          title="WhatsApp"
                          disabled={notifyingResult === `${r.id}-whatsapp`}
                          onClick={() => notifyOne(r.id, "whatsapp")}
                          className="p-1.5 rounded-lg hover:bg-black/5 dark:hover:bg-white/10 disabled:opacity-40"
                        >
                          <MessageCircle size={13} />
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
                {examResults.length === 0 && (
                  <tr>
                    <td
                      colSpan={5}
                      className="p-3 text-center text-[color:var(--text-muted)]"
                    >
                      No results yet.
                    </td>
                  </tr>
                )}
              </tbody>
            </table>
          </div>

          {ranking.length > 0 && (
            <div>
              <p className="text-xs font-medium mb-1 flex items-center gap-1">
                <Trophy size={12} /> Ranking (best attempt per student)
              </p>
              <ol className="text-sm flex flex-col gap-1">
                {(ranking || []).map((r) => (
                  <li key={r.studentId} className="flex justify-between">
                    <span>
                      #{r.rank} {r.studentName}
                    </span>
                    <span
                      className={r.isPassed ? "text-green-600" : "text-red-500"}
                    >
                      {r.result}/{r.fullMark}
                    </span>
                  </li>
                ))}
              </ol>
            </div>
          )}

          <div className="border-t border-black/5 dark:border-white/10 pt-3">
            <p className="text-xs font-medium mb-2">
              {editingResultId ? "Edit result" : "Add / retake result"}
            </p>
            <div className="grid grid-cols-2 gap-3">
              <StudentCombobox
                students={editingResultId ? eligibleStudents : addableStudents}
                value={resultForm.studentId}
                disabled={!!editingResultId}
                onChange={(id) =>
                  setResultForm({ ...resultForm, studentId: id })
                }
              />
              <Select
                label="Status"
                value={resultForm.statusId}
                onChange={(e) =>
                  setResultForm({ ...resultForm, statusId: e.target.value })
                }
              >
                <option value="">Select status</option>
                {(statuses || []).map((s) => (
                  <option key={s.id} value={s.id}>
                    {s.name}
                  </option>
                ))}
              </Select>
            </div>
            <Input
              label="Score"
              type="number"
              min={0}
              value={resultForm.resultScore}
              onChange={(e) =>
                setResultForm({ ...resultForm, resultScore: e.target.value })
              }
            />
            <label className="flex items-center gap-2 text-sm mt-2">
              <input
                type="checkbox"
                checked={resultForm.exceptFullMark}
                onChange={(e) =>
                  setResultForm({
                    ...resultForm,
                    exceptFullMark: e.target.checked,
                  })
                }
              />
              Exempted from full mark
            </label>
            <div className="flex gap-2 mt-3">
              <Button
                icon={Send}
                onClick={handleSaveResult}
                disabled={!resultForm.studentId || !resultForm.statusId}
              >
                {editingResultId ? "Save changes" : "Save & notify student"}
              </Button>
              {editingResultId && (
                <Button
                  variant="ghost"
                  onClick={() => {
                    setEditingResultId(null);
                    setResultForm(EMPTY_RESULT_FORM);
                  }}
                >
                  Cancel edit
                </Button>
              )}
            </div>
          </div>
        </div>
      </Modal>
    </div>
  );
}
