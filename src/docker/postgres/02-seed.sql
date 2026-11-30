-- Sample data for local development. Runs once, after 01-migrations.sh created the tables.
INSERT INTO identity_users ("Id", "Email", "Name", "Disabled", "LastLogin", "CreatedDate", "ModifiedDate", "DeletedDate")
VALUES
    ('11111111-1111-1111-1111-111111111111', 'admin@projectsetup.local', 'Admin User',    false, now() - interval '1 hour', now() - interval '30 days', now() - interval '1 hour', NULL),
    ('22222222-2222-2222-2222-222222222222', 'jane.doe@projectsetup.local', 'Jane Doe',   false, now() - interval '2 days', now() - interval '20 days', now() - interval '2 days', NULL),
    ('33333333-3333-3333-3333-333333333333', 'john.smith@projectsetup.local', 'John Smith', false, NULL,                    now() - interval '10 days', now() - interval '10 days', NULL),
    ('44444444-4444-4444-4444-444444444444', 'disabled@projectsetup.local', 'Disabled User', true, NULL,                   now() - interval '5 days',  now() - interval '1 day',   NULL),
    ('55555555-5555-5555-5555-555555555555', 'deleted@projectsetup.local', 'Deleted User',  false, NULL,                   now() - interval '15 days', now() - interval '3 days',  now() - interval '3 days')
ON CONFLICT ("Id") DO NOTHING;
