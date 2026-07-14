#!/usr/bin/env bash
# Builds the React front-end and copies the production bundle into the
# API project's wwwroot folder, so `dotnet publish` embeds the SPA into
# the single output executable.
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
CLIENT_DIR="$ROOT_DIR/client"
WWWROOT_DIR="$ROOT_DIR/backend/Api/wwwroot"

echo "==> Installing client dependencies..."
cd "$CLIENT_DIR"
npm install

echo "==> Building React app (production)..."
npm run build

echo "==> Clearing old wwwroot content..."
rm -rf "${WWWROOT_DIR:?}"/*

echo "==> Copying build output into Api/wwwroot..."
cp -r "$CLIENT_DIR/dist/"* "$WWWROOT_DIR/"

echo "==> Done. You can now run:  cd backend/Api && dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ./publish"
