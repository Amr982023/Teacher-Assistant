import { useEffect, useState } from "react";
import { User, Mail, Phone, Shield, Pencil, X, Check } from "lucide-react";
import { usersApi } from "../../api/endpoints";
import { apiErrorMessage } from "../../api/client";
import { useAuthStore } from "../../store/authStore";
import PageHeader from "../../components/ui/PageHeader";
import Button from "../../components/ui/Button";
import { Input, Select, Badge } from "../../components/ui/primitives";

export default function ProfilePage() {
  const authUser = useAuthStore((s) => s.user);
  const setAuthUser = useAuthStore((s) => s.setUser);

  const [profile, setProfile] = useState(null);
  const [loading, setLoading] = useState(true);
  const [editing, setEditing] = useState(false);
  const [form, setForm] = useState(null);
  const [error, setError] = useState("");
  const [saving, setSaving] = useState(false);

  function load() {
    if (!authUser?.id) return;
    setLoading(true);
    usersApi
      .get(authUser.id)
      .then((data) => setProfile(data))
      .finally(() => setLoading(false));
  }
  useEffect(load, [authUser?.id]);

  function startEdit() {
    setForm({
      firstName: profile.firstName ?? "",
      lastName: profile.lastName ?? "",
      midName: profile.midName ?? "",
      phone: profile.phone ?? profile.personalPhone ?? "",
      gender: profile.gender ?? "Male",
      email: profile.email ?? "",
    });
    setError("");
    setEditing(true);
  }

  async function handleSave(e) {
    e.preventDefault();
    setError("");
    setSaving(true);
    try {
      await usersApi.update(authUser.id, {
        firstName: form.firstName,
        lastName: form.lastName,
        midName: form.midName || null,
        phone: form.phone,
        gender: form.gender,
        email: form.email,
      });
      setEditing(false);
      load();
      // keep the topbar name in sync if it changed
      const fullName = [form.firstName, form.midName, form.lastName]
        .filter(Boolean)
        .join(" ");
      setAuthUser?.({ ...authUser, fullName });
    } catch (err) {
      setError(apiErrorMessage(err));
    } finally {
      setSaving(false);
    }
  }

  if (loading && !profile) {
    return (
      <div>
        <PageHeader
          title="My Profile"
          subtitle="View and manage your account details."
        />
        <div className="glass-panel p-6 animate-pulse h-64" />
      </div>
    );
  }

  return (
    <div>
      <PageHeader
        title="My Profile"
        subtitle="View and manage your account details."
        actions={
          !editing && (
            <Button icon={Pencil} onClick={startEdit}>
              Edit profile
            </Button>
          )
        }
      />

      <div className="glass-panel p-6 max-w-2xl">
        <div className="flex items-center gap-4 mb-6">
          <div className="h-16 w-16 rounded-full btn-gradient flex items-center justify-center text-xl font-semibold">
            {profile?.fullName?.slice(0, 1)?.toUpperCase() || (
              <User size={24} />
            )}
          </div>
          <div>
            <h3 className="text-lg font-semibold">{profile?.fullName}</h3>
            <p className="text-sm text-[color:var(--text-muted)]">
              @{profile?.userName}
            </p>
          </div>
          <div className="ml-auto flex flex-col items-end gap-2">
            <Badge tone="accent">{profile?.roleName || "No role"}</Badge>
            <Badge tone={profile?.isActive ? "success" : "danger"}>
              {profile?.isActive ? "Active" : "Disabled"}
            </Badge>
          </div>
        </div>

        {!editing ? (
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <InfoRow icon={Mail} label="Email" value={profile?.email} />
            <InfoRow
              icon={Phone}
              label="Phone"
              value={profile?.phone ?? profile?.personalPhone}
            />
            <InfoRow icon={User} label="Gender" value={profile?.gender} />
            <InfoRow
              icon={Shield}
              label="Role"
              value={profile?.roleName || "—"}
            />
          </div>
        ) : (
          <form onSubmit={handleSave} className="flex flex-col gap-3">
            <div className="grid grid-cols-2 gap-3">
              <Input
                label="First name"
                value={form.firstName}
                onChange={(e) =>
                  setForm({ ...form, firstName: e.target.value })
                }
                required
              />
              <Input
                label="Last name"
                value={form.lastName}
                onChange={(e) => setForm({ ...form, lastName: e.target.value })}
                required
              />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <Input
                label="Middle name"
                value={form.midName}
                onChange={(e) => setForm({ ...form, midName: e.target.value })}
              />
              <Select
                label="Gender"
                value={form.gender}
                onChange={(e) => setForm({ ...form, gender: e.target.value })}
              >
                <option value="Male">Male</option>
                <option value="Female">Female</option>
              </Select>
            </div>
            <div className="grid grid-cols-2 gap-3">
              <Input
                label="Phone"
                value={form.phone}
                onChange={(e) => setForm({ ...form, phone: e.target.value })}
                required
              />
              <Input
                label="Email"
                type="email"
                value={form.email}
                onChange={(e) => setForm({ ...form, email: e.target.value })}
                required
              />
            </div>
            {error && <p className="text-sm text-red-500">{error}</p>}
            <div className="flex justify-end gap-2 mt-2">
              <Button
                type="button"
                variant="ghost"
                icon={X}
                onClick={() => setEditing(false)}
              >
                Cancel
              </Button>
              <Button type="submit" icon={Check} disabled={saving}>
                {saving ? "Saving..." : "Save changes"}
              </Button>
            </div>
          </form>
        )}
      </div>
    </div>
  );
}

function InfoRow({ icon: Icon, label, value }) {
  return (
    <div className="flex items-start gap-3 p-3 rounded-xl bg-black/[0.02] dark:bg-white/[0.03]">
      <Icon size={16} className="mt-0.5 text-[color:var(--text-muted)]" />
      <div>
        <p className="text-[11px] uppercase tracking-wide text-[color:var(--text-muted)]">
          {label}
        </p>
        <p className="text-sm font-medium">{value || "—"}</p>
      </div>
    </div>
  );
}
