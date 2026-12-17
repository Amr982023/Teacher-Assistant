import { useEffect, useMemo, useState } from "react";
import {
  Wallet,
  TrendingUp,
  TrendingDown,
  Plus,
  Lock,
  Unlock,
  ArrowDownCircle,
  ArrowUpCircle,
  AlertTriangle,
  CheckCircle2,
} from "lucide-react";
import { cashDrawerApi, lookupsApi } from "../../api/endpoints";
import { apiErrorMessage } from "../../api/client";
import { money } from "../../lib/money";
import DataTable from "../../components/ui/DataTable";
import Modal from "../../components/ui/Modal";
import PageHeader from "../../components/ui/PageHeader";
import Button from "../../components/ui/Button";
import { Input, Select, Card, Badge } from "../../components/ui/primitives";
import PermissionGate from "../../components/ui/PermissionGate";
import { PERMISSIONS } from "../../lib/permissions";

const PAGE_SIZE = 25;
const EMPTY_MANUAL = { direction: "Out", amount: "", note: "", paymentMethodId: "" };

const KIND_LABELS = {
  Collection: "تحصيل",
  Settlement: "سداد متبقٍّ",
  Refund: "مرتجع",
  Expense: "مصروف",
  Reversal: "قيد عكسي",
  Manual: "حركة يدوية",
};

function Stat({ icon: Icon, label, value, hint, accent }) {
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
        {hint && <p className="text-xs text-[color:var(--text-muted)]">{hint}</p>}
      </div>
    </Card>
  );
}

export default function CashDrawerPage() {
  const [session, setSession] = useState(null);
  const [sessionMissing, setSessionMissing] = useState(false);
  const [summary, setSummary] = useState(null);
  const [ledger, setLedger] = useState([]);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [loading, setLoading] = useState(true);
  const [methods, setMethods] = useState([]);

  const [fromDate, setFromDate] = useState("");
  const [toDate, setToDate] = useState("");
  const [methodFilter, setMethodFilter] = useState("");

  const [manualOpen, setManualOpen] = useState(false);
  const [manualForm, setManualForm] = useState(EMPTY_MANUAL);
  const [closeOpen, setCloseOpen] = useState(false);
  const [countedCash, setCountedCash] = useState("");
  const [closeNotes, setCloseNotes] = useState("");
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");

  const loadSession = () =>
    cashDrawerApi
      .currentSession()
      .then((s) => {
        setSession(s);
        setSessionMissing(false);
      })
      .catch(() => {
        setSession(null);
        setSessionMissing(true);
      });

  const loadSummary = () =>
    cashDrawerApi
      .summary({ from: fromDate || undefined, to: toDate || undefined })
      .then(setSummary)
      .catch((err) => setError(apiErrorMessage(err)));

  function loadLedger(targetPage = page) {
    setLoading(true);
    cashDrawerApi
      .ledger({
        from: fromDate || undefined,
        to: toDate || undefined,
        methodId: methodFilter || undefined,
        page: targetPage,
        pageSize: PAGE_SIZE,
      })
      .then((res) => {
        setLedger(res.items);
        setTotalCount(res.totalCount);
        setPage(targetPage);
      })
      .catch((err) => setError(apiErrorMessage(err)))
      .finally(() => setLoading(false));
  }

  useEffect(() => {
    lookupsApi.paymentMethods(true).then(setMethods).catch(() => setMethods([]));
    loadSession();
  }, []);

  useEffect(() => {
    loadSummary();
    loadLedger(1);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [fromDate, toDate, methodFilter]);

  const expectedCash = session ? Number(session.expectedCashClosing ?? 0) : 0;
  const variance = useMemo(() => {
    if (countedCash === "") return null;
    return Number(countedCash || 0) - expectedCash;
  }, [countedCash, expectedCash]);

  const totalPages = Math.max(1, Math.ceil(totalCount / PAGE_SIZE));

  async function handleOpenSession() {
    setBusy(true);
    setError("");
    try {
      const opened = await cashDrawerApi.openSession(null);
      setSession(opened);
      setSessionMissing(false);
      setNotice("تم فتح الصندوق. رصيد الافتتاح محسوب من كل الحركات السابقة.");
      loadSummary();
      loadLedger(1);
    } catch (err) {
      setError(apiErrorMessage(err));
    } finally {
      setBusy(false);
    }
  }

  async function handleCloseSession(e) {
    e.preventDefault();
    if (!session) return;
    setBusy(true);
    setError("");
    try {
      await cashDrawerApi.closeSession(session.id, Number(countedCash || 0), closeNotes || null);
      setCloseOpen(false);
      setCountedCash("");
      setCloseNotes("");
      setNotice("أُغلق الصندوق وسُجّل الفرق كما هو.");
      await loadSession();
      loadSummary();
      loadLedger(1);
    } catch (err) {
      setError(apiErrorMessage(err));
    } finally {
      setBusy(false);
    }
  }

  async function handleAddManual(e) {
    e.preventDefault();
    setError("");
    try {
      await cashDrawerApi.addManual({
        direction: manualForm.direction,
        amount: Number(manualForm.amount),
        note: manualForm.note,
        paymentMethodId: manualForm.paymentMethodId ? Number(manualForm.paymentMethodId) : null,
      });
      setManualOpen(false);
      setManualForm(EMPTY_MANUAL);
      await loadSession();
      loadSummary();
      loadLedger(1);
    } catch (err) {
      setError(apiErrorMessage(err));
    }
  }

  const columns = [
    {
      key: "businessDate",
      header: "اليوم",
      render: (r) => r.businessDate,
    },
    {
      key: "kind",
      header: "النوع",
      render: (r) => (
        <Badge tone={r.direction === "In" ? "success" : "danger"}>
          {KIND_LABELS[r.kind] || r.kind}
        </Badge>
      ),
    },
    { key: "paymentMethodName", header: "طريقة الدفع" },
    { key: "note", header: "البيان", render: (r) => r.note || "—" },
    {
      key: "amount",
      header: "المبلغ",
      render: (r) => (
        <span className={r.direction === "In" ? "text-green-600" : "text-red-500"}>
          {r.direction === "In" ? "+" : "−"}
          {money(r.amount)}
        </span>
      ),
    },
    {
      key: "balanceAfter",
      header: "رصيد الصندوق",
      render: (r) => money(r.balanceAfter),
    },
    {
      key: "session",
      header: "الجلسة",
      render: (r) =>
        r.drawerSessionId ? (
          <span className="text-xs text-[color:var(--text-muted)]">#{r.drawerSessionId}</span>
        ) : (
          <span className="text-xs text-amber-600">قبل الجلسات</span>
        ),
    },
  ];

  return (
    <div>
      <PageHeader
        title="الصندوق"
        subtitle="كل حركة نقدية بتاريخ عملها وطريقتها، وإغلاق بنقد معدود وفرق مسجّل."
        actions={
          <div className="flex gap-2">
            <PermissionGate permission={PERMISSIONS.ManageCashDrawer}>
              {session ? (
                <Button icon={Lock} onClick={() => setCloseOpen(true)}>
                  إغلاق الصندوق
                </Button>
              ) : (
                <Button icon={Unlock} onClick={handleOpenSession} disabled={busy}>
                  فتح الصندوق
                </Button>
              )}
            </PermissionGate>
            {session && (
              <PermissionGate permission={PERMISSIONS.ManageCashDrawer}>
                <Button variant="ghost" icon={Plus} onClick={() => setManualOpen(true)}>
                  حركة يدوية
                </Button>
              </PermissionGate>
            )}
          </div>
        }
      />

      {error && (
        <div className="glass-panel p-3 mb-3 text-sm text-red-600 flex items-center gap-2">
          <AlertTriangle size={16} /> {error}
        </div>
      )}
      {notice && (
        <div className="glass-panel p-3 mb-3 text-sm text-green-700 flex items-center gap-2">
          <CheckCircle2 size={16} /> {notice}
        </div>
      )}

      {/* Session panel: what the box holds right now and what the ledger expects. */}
      <Card className="mb-4">
        {session ? (
          <>
            <div className="flex flex-wrap items-center justify-between gap-3 mb-3">
              <div className="flex items-center gap-2">
                <Badge tone="success">صندوق مفتوح</Badge>
                <span className="text-sm text-[color:var(--text-muted)]">
                  فتحه {session.openedByName} — {new Date(session.openedAt).toLocaleString("ar-EG")}
                </span>
                {session.isAutoOpened && <Badge tone="warning">فتح تلقائي</Badge>}
              </div>
              <span className="text-sm text-[color:var(--text-muted)]">
                {session.transactionCount} حركة في هذه الجلسة
              </span>
            </div>
            <div className="grid grid-cols-2 lg:grid-cols-4 gap-4 text-sm">
              <div>
                <p className="text-[color:var(--text-muted)]">رصيد الافتتاح (كل الطرق)</p>
                <p className="text-lg font-semibold">{money(session.openingBalance)}</p>
              </div>
              <div>
                <p className="text-[color:var(--text-muted)]">افتتاح النقد</p>
                <p className="text-lg font-semibold">{money(session.openingCash)}</p>
              </div>
              <div>
                <p className="text-[color:var(--text-muted)]">المتوقع في الدرج الآن</p>
                <p className="text-lg font-semibold text-[rgb(var(--accent))]">
                  {money(session.expectedCashClosing)}
                </p>
              </div>
              <div>
                <p className="text-[color:var(--text-muted)]">رصيد الصندوق (كل الطرق)</p>
                <p className="text-lg font-semibold">{money(session.expectedClosing)}</p>
              </div>
            </div>
          </>
        ) : (
          <div className="flex flex-wrap items-center justify-between gap-3">
            <div>
              <p className="font-semibold">لا يوجد صندوق مفتوح</p>
              <p className="text-sm text-[color:var(--text-muted)]">
                افتح جلسة قبل تسجيل أي حركة نقدية. رصيد الافتتاح يُحسب تلقائياً من كل الحركات
                السابقة، ولا يُكتب يدوياً.
              </p>
            </div>
            {sessionMissing && (
              <span className="text-xs text-[color:var(--text-muted)]">
                (يُفتح تلقائياً مع أول حركة إن لم تفتحه أنت)
              </span>
            )}
          </div>
        )}
      </Card>

      <Modal open={manualOpen} onClose={() => setManualOpen(false)} title="حركة يدوية في الصندوق">
        <form onSubmit={handleAddManual} className="flex flex-col gap-3">
          <Select
            label="الاتجاه"
            value={manualForm.direction}
            onChange={(e) => setManualForm({ ...manualForm, direction: e.target.value })}
          >
            <option value="In">داخل (إيداع)</option>
            <option value="Out">خارج (سحب أو مصروف)</option>
          </Select>
          <Input
            label="المبلغ"
            type="number"
            min={0.01}
            step="0.01"
            value={manualForm.amount}
            onChange={(e) => setManualForm({ ...manualForm, amount: e.target.value })}
            required
          />
          <Select
            label="طريقة الدفع"
            value={manualForm.paymentMethodId}
            onChange={(e) => setManualForm({ ...manualForm, paymentMethodId: e.target.value })}
          >
            <option value="">الافتراضي (نقد)</option>
            {methods.map((m) => (
              <option key={m.id} value={m.id}>
                {m.name}
              </option>
            ))}
          </Select>
          <Input
            label="البيان"
            value={manualForm.note}
            onChange={(e) => setManualForm({ ...manualForm, note: e.target.value })}
            placeholder="مثال: إيجار الشهر، سحب نقدي…"
            required
          />
          {error && <p className="text-sm text-red-500">{error}</p>}
          <div className="flex justify-end gap-2 mt-2">
            <Button type="button" variant="ghost" onClick={() => setManualOpen(false)}>
              إلغاء
            </Button>
            <Button type="submit">حفظ</Button>
          </div>
        </form>
      </Modal>

      <Modal
        open={closeOpen}
        onClose={() => setCloseOpen(false)}
        title="إغلاق الصندوق والمطابقة"
      >
        <form onSubmit={handleCloseSession} className="flex flex-col gap-3">
          <div className="glass rounded-xl p-3 text-sm flex flex-col gap-2">
            <div className="flex justify-between">
              <span>الافتتاح</span>
              <span>{money(session?.openingBalance)}</span>
            </div>
            <div className="flex justify-between">
              <span>المحصّل في الجلسة</span>
              <span>{money(session?.collected)}</span>
            </div>
            <div className="flex justify-between">
              <span>الخارج في الجلسة</span>
              <span>{money(session?.paidOut)}</span>
            </div>
            <div className="flex justify-between font-semibold">
              <span>المتوقع نقداً في الدرج</span>
              <span>{money(expectedCash)}</span>
            </div>
          </div>

          <Input
            label="النقد المعدود فعلياً"
            type="number"
            min={0}
            step="0.01"
            value={countedCash}
            onChange={(e) => setCountedCash(e.target.value)}
            required
          />

          {variance !== null && (
            <p
              className={`text-sm font-medium ${
                Math.abs(variance) < 0.01
                  ? "text-green-600"
                  : variance < 0
                    ? "text-red-500"
                    : "text-amber-600"
              }`}
            >
              {Math.abs(variance) < 0.01
                ? "مطابق تماماً."
                : variance < 0
                  ? `نقص في الدرج: ${money(Math.abs(variance))}`
                  : `زيادة في الدرج: ${money(variance)}`}
            </p>
          )}

          <Input
            label="ملاحظة الإغلاق (سبب الفرق إن وُجد)"
            value={closeNotes}
            onChange={(e) => setCloseNotes(e.target.value)}
          />
          {error && <p className="text-sm text-red-500">{error}</p>}
          <p className="text-xs text-[color:var(--text-muted)]">
            بعد الإغلاق تُقفل الجلسة ولا تُعدّل. أي تصحيح بعدها يكون حركة جديدة في الصندوق
            التالي، حتى يظل الفرق مرئياً.
          </p>
          <div className="flex justify-end gap-2 mt-2">
            <Button type="button" variant="ghost" onClick={() => setCloseOpen(false)}>
              إلغاء
            </Button>
            <Button type="submit" icon={Lock} disabled={busy}>
              إغلاق الصندوق
            </Button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
