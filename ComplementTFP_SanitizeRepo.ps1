# ComplementTFP_SanitizeRepo.ps1
# Nettoyage du repo Git (retire bin/obj/.vs/packages/etc de l'index)

$ErrorActionPreference = "Stop"

function Info($m){ Write-Host "[INFO] $m" -ForegroundColor Cyan }
function Warn($m){ Write-Host "[WARN] $m" -ForegroundColor Yellow }

if (-not (Test-Path ".git")) {
    throw "Pas dans un repo Git (.git introuvable). Lance ce script à la racine du repo."
}

Info "Repo: $(Get-Location)"

# --- .gitignore propre ---
$gitignore = @"
# --- Visual Studio ---
.vs/
*.suo
*.user
*.userosscache
*.sln.docstates
*.VC.db
*.VC.VC.opendb

# --- Build outputs ---
[Bb]in/
[Oo]bj/
[Dd]ebug/
[Rr]elease/
x64/
x86/

# --- NuGet ---
packages/
*.nupkg
*.snupkg

# --- ClickOnce / publish ---
app.publish/
*.application
*.manifest

# --- Logs / temp ---
*.log
*.tmp
"@

Info "Écriture .gitignore"
$gitignore | Set-Content -Path ".gitignore" -Encoding UTF8

# --- Retrait des artefacts de l'index git (sans supprimer du disque) ---
Info "Nettoyage de l'index git (artefacts)"
$paths = @(
  ".vs",
  "bin",
  "obj",
  "packages",
  "app.publish",
  "*.suo",
  "*.user",
  "*.application",
  "*.manifest"
)

foreach ($p in $paths) {
    git rm -r --cached --ignore-unmatch $p 2>$null | Out-Null
}

# Re-ajout propre
git rm -r --cached . | Out-Null
git add . | Out-Null

# Commit
$stamp = Get-Date -Format "yyyyMMdd_HHmmss"
git commit -m "chore: sanitize repo (remove build artifacts) [$stamp]" | Out-Host

Info "Nettoyage terminé."
git status
