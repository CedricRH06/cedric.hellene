#!/bin/sh
# Applies every module's idempotent EF script mounted in /migrations (Identity first, by file name).
# `dotnet ef migrations script` writes a UTF-8 BOM, which psql rejects: strip it before piping.
set -e
BOM=$(printf '\357\273\277')  # POSIX octal escapes: works with busybox sed (alpine) and GNU sed
for f in /migrations/*.sql; do
  [ -e "$f" ] || continue
  echo "Applying $f"
  sed "1s/^$BOM//" "$f" | psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname "$POSTGRES_DB"
done
