import { useAuthStore } from '../../store/authStore'
import { hasPermission } from '../../lib/permissions'

export function usePermission(permission) {
  const mask = useAuthStore((s) => s.user?.permissionsMask ?? 0)
  return hasPermission(mask, permission)
}

export default function PermissionGate({ permission, children, fallback = null }) {
  const allowed = usePermission(permission)
  return allowed ? children : fallback
}
