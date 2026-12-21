-- Idempotent migration for existing databases:
-- Replaces can_view_audit with can_lock and can_unlock.
BEGIN;

ALTER TABLE public.role_permissions
    ADD COLUMN IF NOT EXISTS can_lock BOOLEAN NOT NULL DEFAULT FALSE;

ALTER TABLE public.role_permissions
    ADD COLUMN IF NOT EXISTS can_unlock BOOLEAN NOT NULL DEFAULT FALSE;

ALTER TABLE public.role_permissions
    DROP CONSTRAINT IF EXISTS chk_role_permissions_audit;

ALTER TABLE public.role_permissions
    DROP COLUMN IF EXISTS can_view_audit;

ALTER TABLE public.role_permissions
    DROP CONSTRAINT IF EXISTS chk_role_permissions_view;

ALTER TABLE public.role_permissions
    ADD CONSTRAINT chk_role_permissions_view
    CHECK (
        can_view = TRUE
        OR (
            can_new = FALSE
            AND can_modify = FALSE
            AND can_lock = FALSE
            AND can_unlock = FALSE));

-- Grant lock/unlock to Admin on routed screens (except Dashboard and Activity Logs).
UPDATE public.role_permissions rp
SET can_lock = TRUE,
    can_unlock = TRUE,
    updated_at = CURRENT_TIMESTAMP
FROM public.roles r, public.menus m
WHERE rp.role_id = r.role_id
  AND rp.menu_id = m.menu_id
  AND r.role_name = 'Admin'
  AND rp.can_view = TRUE
  AND m.route_path IS NOT NULL
  AND m.menu_code NOT IN ('DASHBOARD', 'ACTIVITY_LOGS')
  AND (rp.can_lock = FALSE OR rp.can_unlock = FALSE);

COMMIT;
