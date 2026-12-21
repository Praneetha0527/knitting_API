-- Ensures lock/unlock columns exist and obsolete view_audit column is removed.
ALTER TABLE role_permissions
ADD COLUMN IF NOT EXISTS can_lock BOOLEAN NOT NULL DEFAULT FALSE;

ALTER TABLE role_permissions
ADD COLUMN IF NOT EXISTS can_unlock BOOLEAN NOT NULL DEFAULT FALSE;

ALTER TABLE role_permissions
DROP CONSTRAINT IF EXISTS chk_role_permissions_audit;

ALTER TABLE role_permissions
DROP COLUMN IF EXISTS can_view_audit;

ALTER TABLE role_permissions
DROP CONSTRAINT IF EXISTS chk_role_permissions_view;

ALTER TABLE role_permissions
ADD CONSTRAINT chk_role_permissions_view
CHECK (
    can_view = TRUE
    OR (
        can_new = FALSE
        AND can_modify = FALSE
        AND can_lock = FALSE
        AND can_unlock = FALSE));
