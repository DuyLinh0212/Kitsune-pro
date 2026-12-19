param(
    [Parameter(Mandatory = $true)]
    [string]$ConnectionUri,

    [string]$PreDataPath = "$PSScriptRoot\kitsune-pre-data.sql",
    [string]$PostDataPath = "$PSScriptRoot\kitsune-post-data.sql",
    [string]$DataDumpPath = "$PSScriptRoot\dumps\supabase-data.dump",
    [string]$PsqlPath = "psql",
    [string]$PgRestorePath = "pg_restore"
)

$ErrorActionPreference = "Continue"

if (-not (Test-Path $PreDataPath)) { throw "Pre-data schema file not found: $PreDataPath" }
if (-not (Test-Path $PostDataPath)) { throw "Post-data schema file not found: $PostDataPath" }

Write-Host "1/3 Applying pre-data schema (tables, sequences, views, functions)..." -ForegroundColor Cyan
& $PsqlPath $ConnectionUri -v ON_ERROR_STOP=1 -f $PreDataPath
if ($LASTEXITCODE -ne 0) { throw "Failed applying pre-data schema (exit code $LASTEXITCODE)." }

if (Test-Path $DataDumpPath) {
    Write-Host "2/3 Restoring ~705,000 rows from dump (this usually takes 20-60 seconds)..." -ForegroundColor Cyan
    & $PgRestorePath --dbname=$ConnectionUri --data-only --no-owner --no-privileges $DataDumpPath
    if ($LASTEXITCODE -ne 0) { throw "Failed restoring data dump (exit code $LASTEXITCODE)." }
}
else {
    Write-Warning "2/3 Data dump not found at $DataDumpPath. Skipping bulk data load."
}

Write-Host "3/3 Applying post-data schema (primary keys, constraints, indexes, triggers, foreign keys)..." -ForegroundColor Cyan
& $PsqlPath $ConnectionUri -v ON_ERROR_STOP=1 -f $PostDataPath
if ($LASTEXITCODE -ne 0) { throw "Failed applying post-data schema (exit code $LASTEXITCODE)." }

Write-Host "PostgreSQL database import complete." -ForegroundColor Green
