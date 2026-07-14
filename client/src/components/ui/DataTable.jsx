import { Spinner, EmptyState } from './primitives'
import { Inbox } from 'lucide-react'

/**
 * columns: [{ key, header, render?: (row) => node }]
 */
export default function DataTable({ columns, rows, loading, emptyLabel = 'No records yet', actions }) {
  if (loading) {
    return (
      <div className="flex items-center justify-center py-16">
        <Spinner />
      </div>
    )
  }

  if (!rows || rows.length === 0) {
    return <EmptyState icon={Inbox} title={emptyLabel} />
  }

  return (
    <div className="overflow-x-auto -mx-2">
      <table className="w-full text-sm border-separate border-spacing-0">
        <thead>
          <tr>
            {columns.map((col) => (
              <th
                key={col.key}
                className="text-left px-4 py-2.5 font-medium text-[color:var(--text-muted)] text-xs uppercase tracking-wide sticky top-0"
              >
                {col.header}
              </th>
            ))}
            {actions && <th className="px-4 py-2.5" />}
          </tr>
        </thead>
        <tbody>
          {rows.map((row, i) => (
            <tr
              key={row.id ?? i}
              className="transition-colors hover:bg-black/[0.03] dark:hover:bg-white/[0.04] rounded-xl"
            >
              {columns.map((col) => (
                <td key={col.key} className="px-4 py-3 border-t border-black/5 dark:border-white/5">
                  {col.render ? col.render(row) : row[col.key]}
                </td>
              ))}
              {actions && (
                <td className="px-4 py-3 border-t border-black/5 dark:border-white/5 text-right whitespace-nowrap">
                  {actions(row)}
                </td>
              )}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
