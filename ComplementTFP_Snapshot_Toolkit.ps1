param(
    [Parameter(Mandatory=$true)]
    [string]$RepoRoot,

    [string]$SourceRoot,
    [switch]$CopySource
)

$ErrorActionPreference = "Stop"

function Write-Info($m){ Write-Host "[INFO] $m" -ForegroundColor Cyan }
function Write-Warn($m){ Write-Host "[WARN] $m" -ForegroundColor Yellow }
function Write-Err ($m){ Write-Host "[ERR ] $m" -ForegroundColor Red }

Write-Info "RepoRoot : $RepoRoot"

if (!(Test-Path $RepoRoot)) {
    throw "RepoRoot introuvable"
}

Set-Location $RepoRoot

# ------------------------------------------------------------------
# 1. Vérification Git
# ------------------------------------------------------------------
if (!(Test-Path (Join-Path $RepoRoot ".git"))) {
    throw "Ce dossier n'est PAS un repo git"
}

Write-Info "Repo Git OK"

# ------------------------------------------------------------------
# 2. Création .gitignore (si absent)
# ------------------------------------------------------------------
$gitignore = Join-Path $RepoRoot ".gitignore"

if (!(Test-Path $gitignore)) {
@"
# Build
bin/
obj/
[Bb]in/
[Oo]bj/

# Visual Studio
.vs/
*.suo
*.user
*.userosscache
*.sln.docstates
*.VC.db
*.VC.VC.opendb

# Windows
Thumbs.db
Desktop.ini

# NuGet legacy
packages/
**/packages/

# Logs
*.log
*.tmp
"@ | Set-Content $gitignore -Encoding utf8

    Write-Info ".gitignore créé"
} else {
    Write-Info ".gitignore déjà présent"
}

# ------------------------------------------------------------------
# 3. Retirer les fichiers polluants de l'index Git
# ------------------------------------------------------------------
Write-Info "Nettoyage index git (sans supprimer du disque)..."

$patterns = @(
    "*.suo",
    "*.user",
    "Thumbs.db",
    "packages"
)

foreach ($p in $patterns) {
    git rm --cached -r --ignore-unmatch $p 2>$null
}

# ------------------------------------------------------------------
# 4. Optionnel : copier un snapshot legacy
# ------------------------------------------------------------------
if ($CopySource) {

    if (!(Test-Path $SourceRoot)) {
        throw "SourceRoot introuvable"
    }

    Write-Warn "COPIE SOURCE ACTIVE"
    Write-Info "Source : $SourceRoot"
    Write-Info "Destination : $RepoRoot"

    Get-ChildItem $RepoRoot -Force |
        Where-Object { $_.Name -ne ".git" } |
        Remove-Item -Recurse -Force

    robocopy $SourceRoot $RepoRoot /MIR /XD ".git" | Out-Null

    Write-Info "Copie terminée"
}

# ------------------------------------------------------------------
# 5. Commit snapshot
# ------------------------------------------------------------------
git add .
git status --short

$stamp = Get-Date -Format "yyyyMMdd_HHmmss"
git commit -m "Snapshot auto ($stamp)" 2>$null

Write-Info "Snapshot terminé"
