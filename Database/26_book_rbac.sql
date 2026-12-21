-- Compatibility for databases that previously enabled book cancellation.
-- Fresh installations have only the four original permissions.
DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM information_schema.columns
               WHERE table_schema='public' AND table_name='role_permissions'
                 AND column_name='can_cancel') THEN
        UPDATE public.role_permissions SET can_cancel = false WHERE can_cancel;
    END IF;
END $$;
