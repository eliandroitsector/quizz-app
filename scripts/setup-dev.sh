#!/usr/bin/env bash
set -euo pipefail

echo "=== QuizMaster Dev Setup ==="

# Install dotnet-ef
dotnet tool install --global dotnet-ef || dotnet tool update --global dotnet-ef

# Install Playwright CLI
npm install -g @playwright/cli@latest --minimum-release-age=0 || true

# Install Playwright browsers
playwright install --with-deps chromium || true

echo "=== Setup complete ==="
