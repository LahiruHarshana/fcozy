#!/bin/bash
# ============================================
#  Cozy Comfort - Stop Script
# ============================================

RED='\033[0;31m'
GREEN='\033[0;32m'
NC='\033[0m'

echo ""
echo "🛑 Stopping Cozy Comfort services..."

# Kill by saved PIDs
if [ -f /tmp/cozy_service.pid ]; then
    PID=$(cat /tmp/cozy_service.pid)
    kill -9 "$PID" 2>/dev/null && echo -e "  ${GREEN}✅ CozyService (PID $PID) stopped${NC}" || true
    rm -f /tmp/cozy_service.pid
fi

if [ -f /tmp/cozy_app.pid ]; then
    PID=$(cat /tmp/cozy_app.pid)
    kill -9 "$PID" 2>/dev/null && echo -e "  ${GREEN}✅ CozyApp (PID $PID) stopped${NC}" || true
    rm -f /tmp/cozy_app.pid
fi

# Also kill by port just in case
lsof -ti:5145 2>/dev/null | xargs kill -9 2>/dev/null || true
lsof -ti:5095 2>/dev/null | xargs kill -9 2>/dev/null || true

echo -e "  ${GREEN}✅ All services stopped${NC}"
echo ""
