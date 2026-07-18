import { useEffect, useState } from "react";
import {
  Wallet,
  TrendingUp,
  TrendingDown,
  Plus,
  ArrowDownCircle,
  ArrowUpCircle,
} from "lucide-react";
import { cashDrawerApi } from "../../api/endpoints";
import { apiErrorMessage } from "../../api/client";
import DataTable from "../../components/ui/DataTable";
import Modal from "../../components/ui/Modal";
import PageHeader from "../../components/ui/PageHeader";
import Button from "../../components/ui/Button";
import { Input, Select, Card, Badge } from "../../components/ui/primitives";
import PermissionGate from "../../components/ui/PermissionGate";
import { PERMISSIONS } from "../../lib/permissions";

const PAGE_SIZE = 25;
const EMPTY_MANUAL_FORM = { direction: "Out", amount: "", note: "" };

const currency = (n) =>
  new Intl.NumberFormat(undefined, {
    style: "currency",
    currency: "USD",
  }).format(n ?? 0);

function SummaryCard({ icon: Icon, label, value, accent }) {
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
      </div>
    </Card>
  );
}

export default function CashDrawerPage() {
  const [summary, setSummary] = useState(null);
  const [ledger, setLedger] = useState([]);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [loading, setLoading] = useState(true);

  const [fromDate, setFromDate] = useState("");
  const [toDate, setToDate] = useState("");

  const [manualOpen, setManualOpen] = useState(false);
  const [manualForm, setManualForm] = useState(EMPTY_MANUAL_FORM);
  const [error, setError] = useState("");

  function loadSummary() {
    cashDrawerApi
      .summary({ from: fromDate || undefined, to: toDate || undefined })
      .then(setSummary);
  }

  function loadLedger(targetPage = page) {
    setLoading(true);
    cashDrawerApi
      .ledger({
        from: fromDate || undefined,
        to: toDate || undefined,
        page: targetPage,
        pageSize: PAGE_SIZE,
      })
      .then((res) => {
        setLedger(res.items);
        setTotalCount(res.totalCount);
        setPage(targetPage);
      })
      .finally(() => setLoading(false));
  }

  useEffect(() => {
    loadSummary();
    loadLedger(1);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [fromDate, toDate]);

  function resetFilters() {
    setFromDate("");
    setToDate("");
  }

  async function handleAddManual(e) {
    e.preventDefault();
    setError("");
    try {
      await cashDrawerApi.addManual({
        direction: manualForm.direction,
        amount: Number(manualForm.amount),
        note: manualForm.note,
      });
      setManualOpen(false);
      setManualForm(EMPTY_MANUAL_FORM);
      loadSummary();
      loadLedger(1);
    } catch (err) {
      setError(apiErrorMessage(err));
    }
  }

  const totalPages = Math.max(1, Math.ceil(totalCount / PAGE_SIZE));

  const columns = [
    {
      key: "dateTime",
      header: "Date",
      render: (r) => new Date(r.dateTime).toLocaleString(),
    },
    {
      key: "direction",
      header: "Type",
      render: (r) => (
        <Badge color={r.direction === "In" ? "green" : "red"}>
          <span className="flex items-center gap-1">
            {r.direction === "In" ? (
              <ArrowUpCircle size={12} />
            ) : (
              <ArrowDownCircle size={12} />
            )}
            {r.direction}
          </span>
        </Badge>
      ),
    },
    { key: "source", header: "Source" },
    { key: "note", header: "Note", render: (r) => r.note || "—" },
    {
      key: "amount",
      header: "Amount",
      render: (r) => (
        <span
          className={r.direction === "In" ? "text-green-600" : "text-red-500"}
        >
          {r.direction === "In" ? "+" : "-"}
          {currency(r.amount)}
        </span>
      ),
    },
    {
      key: "balanceAfter",
      header: "Balance",
      render: (r) => currency(r.balanceAfter),
    },
  ];

  return (
    <div>
      <PageHeader
        title="Cash Drawer"
        subtitle="Live tracking of every payment, deduction, and manual entry."
        actions={
          <PermissionGate permission={PERMISSIONS.ManageCashDrawer}>
            <Button icon={Plus} onClick={() => setManualOpen(true)}>
              Manual entry
            </Button>
          </PermissionGate>
        }
      />

      {summary && (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4 mb-4">
          <SummaryCard
            icon={Wallet}
            label="Current balance"
            value={currency(summary.currentBalance)}
            accent="99,102,241"
          />
          <SummaryCard
            icon={TrendingUp}
            label="Total in (range)"
            value={currency(summary.totalIn)}
            accent="34,197,94"
          />
          <SummaryCard
            icon={TrendingDown}
            label="Total out (range)"
            value={currency(summary.totalOut)}
            accent="239,68,68"
          />
          <SummaryCard
            icon={Wallet}
            label="Net (range)"
            value={currency(summary.netForRange)}
            accent="56,189,248"
          />
        </div>
      )}

      <div className="glass-panel p-3 mb-3 flex flex-wrap items-end gap-3">
        <Input
          label="From"
          type="date"
          value={fromDate}
          onChange={(e) => setFromDate(e.target.value)}
        />
        <Input
          label="To"
          type="date"
          value={toDate}
          onChange={(e) => setToDate(e.target.value)}
        />
        <Button variant="ghost" onClick={resetFilters}>
          Reset filters
        </Button>
      </div>

      <div className="glass-panel p-2">
        <DataTable
          columns={columns}
          rows={ledger}
          loading={loading}
          emptyLabel="No transactions yet."
        />
      </div>

      {totalPages > 1 && (
        <div className="flex items-center justify-center gap-3 mt-3 text-sm">
          <Button
            variant="ghost"
            disabled={page <= 1}
            onClick={() => loadLedger(page - 1)}
          >
            Previous
          </Button>
          <span>
            Page {page} of {totalPages}
          </span>
          <Button
            variant="ghost"
            disabled={page >= totalPages}
            onClick={() => loadLedger(page + 1)}
          >
            Next
          </Button>
        </div>
      )}

      <Modal
        open={manualOpen}
        onClose={() => setManualOpen(false)}
        title="Manual cash entry"
      >
        <form onSubmit={handleAddManual} className="flex flex-col gap-3">
          <Select
            label="Direction"
            value={manualForm.direction}
            onChange={(e) =>
              setManualForm({ ...manualForm, direction: e.target.value })
            }
          >
            <option value="In">Cash in</option>
            <option value="Out">Cash out</option>
          </Select>
          <Input
            label="Amount"
            type="number"
            min={0.01}
            step="0.01"
            value={manualForm.amount}
            onChange={(e) =>
              setManualForm({ ...manualForm, amount: e.target.value })
            }
            required
          />
          <Input
            label="Note"
            value={manualForm.note}
            onChange={(e) =>
              setManualForm({ ...manualForm, note: e.target.value })
            }
            placeholder="e.g. Monthly rent, cash withdrawal…"
            required
          />
          {error && <p className="text-sm text-red-500">{error}</p>}
          <div className="flex justify-end gap-2 mt-2">
            <Button
              type="button"
              variant="ghost"
              onClick={() => setManualOpen(false)}
            >
              Cancel
            </Button>
            <Button type="submit">Save entry</Button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
