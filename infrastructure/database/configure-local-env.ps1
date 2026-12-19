param(
    [string]$DatabaseName = "Kitsune-local",
    [string]$DbHost = "localhost",
    [int]$Port = 5432,
    [string]$Username = "postgres",
    [string]$PgBinDir = "D:\PostgreSQL\18\bin"
)

$ErrorActionPreference = "Continue"
$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..\..")
$envLocalPath = Join-Path $repoRoot ".env.local"
$psqlExe = Join-Path $PgBinDir "psql.exe"

$securePass = Read-Host "Nhap mat khau PostgreSQL local (user '$Username') de luu vao .env.local" -AsSecureString
$bstr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($securePass)
try {
    $plainPass = [Runtime.InteropServices.Marshal]::PtrToStringAuto($bstr)
}
finally {
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstr)
}

if ([string]::IsNullOrEmpty($plainPass)) {
    Write-Error "Mat khau trong."
    exit 1
}

if (Test-Path $psqlExe) {
    $env:PGPASSWORD = $plainPass
    try {
        & $psqlExe -h $DbHost -p $Port -U $Username -d $DatabaseName -tAc "SELECT 1;" | Out-Null
        if ($LASTEXITCODE -ne 0) {
            Write-Error "Khong ket noi duoc toi database '$DatabaseName'. Hay kiem tra lai mat khau."
            exit 1
        }
    }
    finally {
        Remove-Item Env:PGPASSWORD -ErrorAction SilentlyContinue
    }
}

$encodedPass = [Uri]::EscapeDataString($plainPass)
$localUri = "postgresql://${Username}:${encodedPass}@${DbHost}:${Port}/${DatabaseName}"

$lines = if (Test-Path $envLocalPath) {
    [System.Collections.Generic.List[string]](Get-Content $envLocalPath)
} else {
    [System.Collections.Generic.List[string]]::new()
}

function Set-EnvLine([System.Collections.Generic.List[string]]$buffer, [string]$key, [string]$value) {
    for ($i = 0; $i -lt $buffer.Count; $i++) {
        if ($buffer[$i] -match "^\s*${key}\s*=") {
            $buffer[$i] = "${key}=${value}"
            return
        }
    }
    $buffer.Add("${key}=${value}")
}

Set-EnvLine $lines "DATABASE_TARGET" "local"
Set-EnvLine $lines "DATABASE_URL_LOCAL" "`"$localUri`""

$hasJwt = $lines | Where-Object { $_ -match '^\s*JWT_SECRET\s*=\s*\S+' }
if (-not $hasJwt) {
    $bytes = New-Object byte[] 32
    [System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
    $jwtHex = ($bytes | ForEach-Object { $_.ToString("x2") }) -join ""
    Set-EnvLine $lines "JWT_SECRET" "`"$jwtHex`""
}

Set-Content -Path $envLocalPath -Value $lines -Encoding UTF8
Write-Host "Da cap nhat DATABASE_TARGET=local, DATABASE_URL_LOCAL va JWT_SECRET trong .env.local (file nay duoc gitignore)." -ForegroundColor Green
