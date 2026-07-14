# Builds the React front-end and copies the production bundle into the
# API project's wwwroot folder, so `dotnet publish` embeds the SPA into
# the single output executable.
$ErrorActionPreference = "Stop"

$RootDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$ClientDir = Join-Path $RootDir "client"
$WwwrootDir = Join-Path $RootDir "backend\Api\wwwroot"

Write-Host "==> Installing client dependencies..."
Push-Location $ClientDir
npm install

Write-Host "==> Building React app (production)..."
npm run build

Write-Host "==> Clearing old wwwroot content..."
Remove-Item -Recurse -Force "$WwwrootDir\*" -ErrorAction SilentlyContinue

Write-Host "==> Copying build output into Api\wwwroot..."
Copy-Item -Recurse -Force "$ClientDir\dist\*" $WwwrootDir

Pop-Location

Write-Host "==> Done. You can now run:"
Write-Host "    cd backend\Api"
Write-Host "    dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o .\publish"
