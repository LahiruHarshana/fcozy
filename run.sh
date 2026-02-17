#!/bin/bash
# ============================================
#  Cozy Comfort - macOS Run Script
#  Run this from the project root folder:
#    chmod +x run.sh && ./run.sh
# ============================================

set -e

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$SCRIPT_DIR"

# Colors
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
CYAN='\033[0;36m'
NC='\033[0m' # No Color

echo ""
echo -e "${CYAN}╔══════════════════════════════════════════╗${NC}"
echo -e "${CYAN}║     🛋️  COZY COMFORT - Project Runner    ║${NC}"
echo -e "${CYAN}╚══════════════════════════════════════════╝${NC}"
echo ""

# ----------------------------
# 1. Check .NET SDK
# ----------------------------
echo -e "${YELLOW}[1/5]${NC} Checking .NET SDK..."
if ! command -v dotnet &> /dev/null; then
    echo -e "${RED}❌ .NET SDK not found. Install it from: https://dotnet.microsoft.com/download${NC}"
    exit 1
fi
DOTNET_VER=$(dotnet --version)
echo -e "  ${GREEN}✅ .NET SDK ${DOTNET_VER} found${NC}"

# ----------------------------
# 2. Restore packages
# ----------------------------
echo ""
echo -e "${YELLOW}[2/5]${NC} Restoring NuGet packages..."
dotnet restore CozyService/CozyService.csproj --verbosity quiet
dotnet restore CozyApp/CozyComfortApp.csproj --verbosity quiet
echo -e "  ${GREEN}✅ Packages restored${NC}"

# ----------------------------
# 3. Build both projects
# ----------------------------
echo ""
echo -e "${YELLOW}[3/5]${NC} Building projects..."
dotnet build CozyService/CozyService.csproj --verbosity quiet --no-restore
dotnet build CozyApp/CozyComfortApp.csproj --verbosity quiet --no-restore
echo -e "  ${GREEN}✅ Build successful${NC}"

# ----------------------------
# 4. Kill any existing instances
# ----------------------------
echo ""
echo -e "${YELLOW}[4/5]${NC} Cleaning up old processes..."
lsof -ti:5145 2>/dev/null | xargs kill -9 2>/dev/null || true
lsof -ti:5095 2>/dev/null | xargs kill -9 2>/dev/null || true
sleep 1
echo -e "  ${GREEN}✅ Ports 5145 & 5095 cleared${NC}"

# ----------------------------
# 5. Start both services
# ----------------------------
echo ""
echo -e "${YELLOW}[5/5]${NC} Starting services..."

# Start CozyService (API) in background
echo -e "  Starting CozyService API..."
cd "$SCRIPT_DIR/CozyService"
dotnet run --launch-profile http > /tmp/cozyservice.log 2>&1 &
SERVICE_PID=$!
cd "$SCRIPT_DIR"

# Wait for API to be ready
echo -n "  Waiting for API"
for i in {1..30}; do
    if curl -s -o /dev/null http://localhost:5145/swagger/index.html 2>/dev/null; then
        echo ""
        echo -e "  ${GREEN}✅ CozyService API running (PID: ${SERVICE_PID})${NC}"
        break
    fi
    echo -n "."
    sleep 1
    if [ $i -eq 30 ]; then
        echo ""
        echo -e "  ${RED}❌ CozyService failed to start. Check /tmp/cozyservice.log${NC}"
        exit 1
    fi
done

# Start CozyApp (Web) in background
echo -e "  Starting CozyApp Web..."
cd "$SCRIPT_DIR/CozyApp"
dotnet run --launch-profile http > /tmp/cozyapp.log 2>&1 &
APP_PID=$!
cd "$SCRIPT_DIR"

# Wait for Web App to be ready
echo -n "  Waiting for Web App"
for i in {1..30}; do
    if curl -s -o /dev/null http://localhost:5095 2>/dev/null; then
        echo ""
        echo -e "  ${GREEN}✅ CozyApp Web running (PID: ${APP_PID})${NC}"
        break
    fi
    echo -n "."
    sleep 1
    if [ $i -eq 30 ]; then
        echo ""
        echo -e "  ${RED}❌ CozyApp failed to start. Check /tmp/cozyapp.log${NC}"
        exit 1
    fi
done

# ----------------------------
# Summary
# ----------------------------
echo ""
echo -e "${CYAN}══════════════════════════════════════════════${NC}"
echo -e "${GREEN}  ✅ All services are running!${NC}"
echo -e "${CYAN}══════════════════════════════════════════════${NC}"
echo ""
echo -e "  ${CYAN}Web App:${NC}        http://localhost:5095"
echo -e "  ${CYAN}API Swagger:${NC}    http://localhost:5145/swagger"
echo ""
echo -e "  ${YELLOW}── Login Credentials ──${NC}"
echo ""
echo -e "  ${CYAN}Seller Login:${NC}   http://localhost:5095/Account/Login"
echo -e "    Email:    seller@cozy.com"
echo -e "    Password: Seller@2026"
echo ""
echo -e "  ${CYAN}Distributor Login:${NC} http://localhost:5095/Account/DistributorLogin"
echo -e "    Aura:     auralogistichub@cozy.com     / Aura@2026"
echo -e "    Nexus:    nexussupplychain@cozy.com    / Nexus@2026"
echo -e "    Velocity: velocitydistribution@cozy.com / Velocity@2026"
echo ""
echo -e "  ${YELLOW}To stop:${NC} ./stop.sh  (or kill PIDs ${SERVICE_PID} & ${APP_PID})"
echo ""

# Save PIDs for stop script
echo "$SERVICE_PID" > /tmp/cozy_service.pid
echo "$APP_PID" > /tmp/cozy_app.pid

# Wait for both processes
wait
