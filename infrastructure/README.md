# Kitsune Infrastructure

Contains database schema artifacts, repeatable PostgreSQL import scripts, Docker definitions, and Neon deployment tooling.

## Database Targets
- **Local (DBeaver / PostgreSQL 18)**: `Kitsune-local`
- **Neon Staging**: `Kitsune-staging`
- **Neon Production**: `Kitsune-production`

## Schema Artifacts
- `database/supabase-schema-raw.sql` — Raw schema dumped from Supabase source project `wzwwopifwhijewbmyywz`.
- `database/kitsune-portable-schema.sql` — Clean portable PostgreSQL DDL (tables, constraints, sequences, indexes, portable views/functions) suitable for vanilla PostgreSQL 17/18 and Neon without Supabase-only `auth.*` RLS dependencies.
- `database/dumps/` (gitignored) — Local binary dump of production rows exported from Supabase for restoring into local & Neon databases.
