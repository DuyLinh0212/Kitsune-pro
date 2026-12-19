param(
    [string]$DatabaseName = "Kitsune-local",
    [string]$DbHost = "localhost",
    [int]$Port = 5432,
    [string]$Username = "postgres",
    [string]$PgBinDir = "D:\PostgreSQL\18\bin"
)

$ErrorActionPreference = "Continue"

$psqlExe = Join-Path $PgBinDir "psql.exe"
$createdbExe = Join-Path $PgBinDir "createdb.exe"
$pgRestoreExe = Join-Path $PgBinDir "pg_restore.exe"

foreach ($tool in @($psqlExe, $createdbExe, $pgRestoreExe)) {
    if (-not (Test-Path $tool)) {
        Write-Error "Khong tim thay cong cu PostgreSQL tai: $tool. Hay truyen -PgBinDir dung thu muc bin."
        exit 1
    }
}

$securePass = Read-Host "Nhap mat khau PostgreSQL local (user '$Username')" -AsSecureString
$bstr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($securePass)
try {
    $plainPass = [Runtime.InteropServices.Marshal]::PtrToStringAuto($bstr)
}
finally {
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstr)
}

if ([string]::IsNullOrEmpty($plainPass)) {
    Write-Error "Mat khau trong. Vui long chay lai va nhap mat khau."
    exit 1
}

$env:PGPASSWORD = $plainPass
try {
    Write-Host "Dang kiem tra ket noi toi PostgreSQL local..." -ForegroundColor Cyan
    & $psqlExe -h $DbHost -p $Port -U $Username -d postgres -tAc "SELECT 1;" | Out-Null
    if ($LASTEXITCODE -ne 0) {
        Write-Error "Ket noi that bai (sai mat khau hoac service PostgreSQL chua chay)."
        exit 1
    }

    $exists = (& $psqlExe -h $DbHost -p $Port -U $Username -d postgres -tAc "SELECT 1 FROM pg_database WHERE datname = '$DatabaseName';").Trim()
    if ($exists -ne "1") {
        Write-Host "Dang tao database '$DatabaseName'..." -ForegroundColor Cyan
        & $createdbExe -h $DbHost -p $Port -U $Username $DatabaseName
        if ($LASTEXITCODE -ne 0) {
            Write-Error "Tao database '$DatabaseName' that bai."
            exit 1
        }
    }
    else {
        Write-Host "Database '$DatabaseName' da ton tai." -ForegroundColor Yellow
        $tableCount = (& $psqlExe -h $DbHost -p $Port -U $Username -d $DatabaseName -tAc "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = 'public';").Trim()
        if ([int]$tableCount -gt 0) {
            Write-Host "Database da co $tableCount bang trong schema public. Bo qua nap lai de tranh trung du lieu." -ForegroundColor Yellow
            exit 0
        }
    }

    $encodedPass = [Uri]::EscapeDataString($plainPass)
    $connectionUri = "postgresql://${Username}:${encodedPass}@${DbHost}:${Port}/${DatabaseName}"

    & (Join-Path $PSScriptRoot "import-postgres.ps1") `
        -ConnectionUri $connectionUri `
        -PsqlPath $psqlExe `
        -PgRestorePath $pgRestoreExe

    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

    Write-Host "`nKiem tra so ban ghi sau khi nap:" -ForegroundColor Green
    $verifySql = 'SELECT ''Vocabularies'' AS table_name, COUNT(*) FROM public."Vocabularies" UNION ALL SELECT ''Kanji'', COUNT(*) FROM public."Kanji" UNION ALL SELECT ''GrammarPoints'', COUNT(*) FROM public."GrammarPoints" UNION ALL SELECT ''Users'', COUNT(*) FROM public."Users";'
    $verifySql | & $psqlExe -h $DbHost -p $Port -U $Username -d $DatabaseName
}
finally {
    Remove-Item Env:PGPASSWORD -ErrorAction SilentlyContinue
}
