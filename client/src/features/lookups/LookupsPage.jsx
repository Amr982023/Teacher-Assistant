import { useEffect, useState } from "react";
import { Plus, Trash2 } from "lucide-react";
import { lookupsApi } from "../../api/endpoints";
import { apiErrorMessage } from "../../api/client";
import DataTable from "../../components/ui/DataTable";
import PageHeader from "../../components/ui/PageHeader";
import Button from "../../components/ui/Button";
import { Input, Select } from "../../components/ui/primitives";
import PermissionGate from "../../components/ui/PermissionGate";
import { PERMISSIONS } from "../../lib/permissions";
import clsx from "clsx";

const SIMPLE_TABS = [
  {
    key: "grades",
    label: "Grades",
    list: lookupsApi.grades,
    create: lookupsApi.createGrade,
    remove: lookupsApi.removeGrade,
  },
  {
    key: "subjects",
    label: "Subjects",
    list: lookupsApi.subjects,
    create: lookupsApi.createSubject,
    remove: lookupsApi.removeSubject,
  },
  {
    key: "messageTypes",
    label: "Message types",
    list: lookupsApi.messageTypes,
    create: lookupsApi.createMessageType,
    remove: lookupsApi.removeMessageType,
  },
  {
    key: "sessionStatuses",
    label: "Session statuses",
    list: lookupsApi.sessionStatuses,
    create: lookupsApi.createSessionStatus,
    remove: lookupsApi.removeSessionStatus,
  },
  {
    key: "examStatuses",
    label: "Exam statuses",
    list: lookupsApi.examStatuses,
    create: lookupsApi.createExamStatus,
    remove: lookupsApi.removeExamStatus,
  },
];

function SimpleLookupTab({ tab }) {
  const [rows, setRows] = useState([]);
  const [name, setName] = useState("");
  const [loading, setLoading] = useState(true);

  function load() {
    setLoading(true);
    tab
      .list()
      .then(setRows)
      .finally(() => setLoading(false));
  }
  useEffect(load, [tab.key]);

  async function handleAdd(e) {
    e.preventDefault();
    if (!name.trim()) return;
    try {
      await tab.create(name.trim());
      setName("");
      load();
    } catch (err) {
      alert(apiErrorMessage(err));
    }
  }

  async function handleRemove(id) {
    if (!confirm("Delete this entry?")) return;
    try {
      await tab.remove(id);
      load();
    } catch (err) {
      alert(apiErrorMessage(err));
    }
  }

  return (
    <div className="flex flex-col gap-4">
      <PermissionGate permission={PERMISSIONS.ManageLookups}>
        <form onSubmit={handleAdd} className="flex gap-2">
          <Input
            placeholder={`New ${tab.label.toLowerCase().replace(/s$/, "")} name`}
            value={name}
            onChange={(e) => setName(e.target.value)}
            className="flex-1"
          />
          <Button type="submit" icon={Plus}>
            Add
          </Button>
        </form>
      </PermissionGate>
      <div className="glass-panel p-2">
        <DataTable
          columns={[{ key: "name", header: "Name" }]}
          rows={rows}
          loading={loading}
          emptyLabel="Nothing here yet."
          actions={(row) => (
            <PermissionGate permission={PERMISSIONS.ManageLookups}>
              <button
                onClick={() => handleRemove(row.id)}
                className="p-2 rounded-lg hover:bg-red-500/10 text-red-500"
              >
                <Trash2 size={15} />
              </button>
            </PermissionGate>
          )}
        />
      </div>
    </div>
  );
}

function FeeHandlersTab() {
  const [rows, setRows] = useState([]);
  const [grades, setGrades] = useState([]);
  const [subjects, setSubjects] = useState([]);
  const [form, setForm] = useState({ subjectId: "", gradeId: "", fees: "" });
  const [loading, setLoading] = useState(true);

  function load() {
    setLoading(true);
    Promise.all([
      lookupsApi.subjectGradeHandlers(),
      lookupsApi.grades(),
      lookupsApi.subjects(),
    ])
      .then(([h, g, s]) => {
        setRows(h);
        setGrades(g);
        setSubjects(s);
      })
      .finally(() => setLoading(false));
  }
  useEffect(load, []);

  async function handleAdd(e) {
    e.preventDefault();
    const fees = Number(form.fees);
    if (!Number.isFinite(fees) || fees <= 0) {
      alert("Fees must be greater than zero.");
      return;
    }

    try {
      await lookupsApi.createSubjectGradeHandler({
        subjectId: Number(form.subjectId),
        gradeId: Number(form.gradeId),
        fees,
      });
      setForm({ subjectId: "", gradeId: "", fees: "" });
      load();
    } catch (err) {
      alert(apiErrorMessage(err));
    }
  }

  async function handleRemove(id) {
    if (!confirm("Delete this fee entry?")) return;
    try {
      await lookupsApi.removeSubjectGradeHandler(id);
      load();
    } catch (err) {
      alert(apiErrorMessage(err));
    }
  }

  return (
    <div className="flex flex-col gap-4">
      <PermissionGate permission={PERMISSIONS.ManageLookups}>
        <form onSubmit={handleAdd} className="grid grid-cols-4 gap-2 items-end">
          <Select
            label="Subject"
            value={form.subjectId}
            onChange={(e) => setForm({ ...form, subjectId: e.target.value })}
            required
          >
            <option value="" disabled>
              Subject
            </option>
            {subjects.map((s) => (
              <option key={s.id} value={s.id}>
                {s.name}
              </option>
            ))}
          </Select>
          <Select
            label="Grade"
            value={form.gradeId}
            onChange={(e) => setForm({ ...form, gradeId: e.target.value })}
            required
          >
            <option value="" disabled>
              Grade
            </option>
            {grades.map((g) => (
              <option key={g.id} value={g.id}>
                {g.name}
              </option>
            ))}
          </Select>
          <Input
            label="Fees"
            type="number"
            min="0.01"
            step="0.01"
            value={form.fees}
            onChange={(e) => setForm({ ...form, fees: e.target.value })}
            required
          />
          <Button type="submit" icon={Plus}>
            Add
          </Button>
        </form>
      </PermissionGate>
      <div className="glass-panel p-2">
        <DataTable
          columns={[
            {
              key: "subject",
              header: "Subject",
              render: (r) => r.subject?.name,
            },
            { key: "grade", header: "Grade", render: (r) => r.grade?.name },
            {
              key: "sessionFees",
              header: "Fees",
              render: (row) => row.sessionFees ?? row.fees ?? "—",
            },
          ]}
          rows={rows}
          loading={loading}
          emptyLabel="No subject/grade fee combinations yet."
          actions={(row) => (
            <PermissionGate permission={PERMISSIONS.ManageLookups}>
              <button
                onClick={() => handleRemove(row.id)}
                className="p-2 rounded-lg hover:bg-red-500/10 text-red-500"
              >
                <Trash2 size={15} />
              </button>
            </PermissionGate>
          )}
        />
      </div>
    </div>
  );
}

function PaymentSettingsTab() {
  const [dueDays, setDueDays] = useState("7");
  const [loading, setLoading] = useState(true);
  const [saved, setSaved] = useState(false);

  function load() {
    setLoading(true);
    lookupsApi
      .paymentSettings()
      .then((s) => setDueDays(String(s.dueDays)))
      .finally(() => setLoading(false));
  }
  useEffect(load, []);

  async function handleSave(e) {
    e.preventDefault();
    try {
      await lookupsApi.updatePaymentSettings(Number(dueDays));
      setSaved(true);
      setTimeout(() => setSaved(false), 2000);
    } catch (err) {
      alert(apiErrorMessage(err));
    }
  }

  if (loading)
    return <p className="text-sm text-[color:var(--text-muted)]">Loading…</p>;

  return (
    <PermissionGate permission={PERMISSIONS.ManageLookups}>
      <form
        onSubmit={handleSave}
        className="glass-panel p-5 flex flex-col gap-3 max-w-sm"
      >
        <Input
          label="Due days"
          type="number"
          min={0}
          step="1"
          value={dueDays}
          onChange={(e) => setDueDays(e.target.value)}
        />
        <p className="text-xs text-[color:var(--text-muted)]">
          Grace period after a month ends before an unpaid balance is flagged
          "Late" on the Outstanding payments page.
        </p>
        <Button type="submit">{saved ? "Saved" : "Save"}</Button>
      </form>
    </PermissionGate>
  );
}

function PaymentMethodsTab() {
  const [items, setItems] = useState([]);
  const [name, setName] = useState("");
  const [isCash, setIsCash] = useState(false);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  function load() {
    setLoading(true);
    lookupsApi
      .paymentMethods(false)
      .then(setItems)
      .catch((err) => setError(apiErrorMessage(err)))
      .finally(() => setLoading(false));
  }
  useEffect(load, []);

  async function handleAdd(e) {
    e.preventDefault();
    setError("");
    try {
      await lookupsApi.createPaymentMethod({ name, isCash, sortOrder: items.length + 1 });
      setName("");
      setIsCash(false);
      load();
    } catch (err) {
      setError(apiErrorMessage(err));
    }
  }

  async function toggleActive(item) {
    setError("");
    try {
      await lookupsApi.updatePaymentMethod(item.id, {
        name: item.name,
        isCash: item.isCash,
        sortOrder: item.sortOrder,
        isActive: !item.isActive,
      });
      load();
    } catch (err) {
      setError(apiErrorMessage(err));
    }
  }

  return (
    <PermissionGate permission={PERMISSIONS.ManageLookups}>
      <div className="flex flex-col gap-4 max-w-2xl">
        <form onSubmit={handleAdd} className="glass-panel p-4 flex flex-wrap items-end gap-3">
          <Input label="اسم الطريقة" value={name} onChange={(e) => setName(e.target.value)} required />
          <label className="flex items-center gap-2 text-sm pb-2">
            <input type="checkbox" checked={isCash} onChange={(e) => setIsCash(e.target.checked)} />
            تُعدّ نقداً في الدرج
          </label>
          <Button type="submit">إضافة</Button>
        </form>
        {error && <p className="text-sm text-red-500">{error}</p>}
        <p className="text-xs text-[color:var(--text-muted)]">
          الطريقة التي تُعلَّم «نقداً» هي وحدها ما يُقارَن بالنقد المعدود عند إغلاق الصندوق.
        </p>
        {loading ? (
          <p className="text-sm text-[color:var(--text-muted)]">جارٍ التحميل…</p>
        ) : (
          <DataTable
            columns={[
              { key: "name", header: "الطريقة" },
              { key: "isCash", header: "نقد", render: (r) => (r.isCash ? "نعم" : "لا") },
              { key: "isActive", header: "الحالة", render: (r) => (r.isActive ? "مفعّلة" : "موقوفة") },
              {
                key: "actions",
                header: "",
                render: (r) => (
                  <Button type="button" variant="ghost" onClick={() => toggleActive(r)}>
                    {r.isActive ? "إيقاف" : "تفعيل"}
                  </Button>
                ),
              },
            ]}
            rows={items}
            loading={false}
            emptyLabel="لا توجد طرق دفع."
          />
        )}
      </div>
    </PermissionGate>
  );
}

export default function LookupsPage() {
  const [active, setActive] = useState("grades");
  const tabs = [
    ...SIMPLE_TABS.slice(0, 2),
    { key: "fees", label: "Subject fees" },
    ...SIMPLE_TABS.slice(2),
    { key: "paymentMethods", label: "طرق الدفع" },
    { key: "paymentSettings", label: "Payment settings" },
  ];

  return (
    <div>
      <PageHeader
        title="Lookups"
        subtitle="Grades, subjects, fees, and the various status lists used across the app."
      />

      <div className="flex flex-wrap gap-1.5 mb-5">
        {tabs.map((t) => (
          <button
            key={t.key}
            onClick={() => setActive(t.key)}
            className={clsx(
              "px-4 py-2 rounded-xl text-sm font-medium transition-all",
              active === t.key
                ? "btn-gradient"
                : "glass text-[color:var(--text-secondary)]",
            )}
          >
            {t.label}
          </button>
        ))}
      </div>

      {active === "fees" ? (
        <FeeHandlersTab />
      ) : active === "paymentMethods" ? (
        <PaymentMethodsTab />
      ) : active === "paymentSettings" ? (
        <PaymentSettingsTab />
      ) : (
        <SimpleLookupTab tab={SIMPLE_TABS.find((t) => t.key === active)} />
      )}
    </div>
  );
}
