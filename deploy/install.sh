#!/bin/bash
# =============================================================================
# Daemon Nexus — Quick Install Script
# =============================================================================
# Usage:
#   The repository is private: clone https://github.com/DaemonLee/daemon-nexus first,
#   then run: ./deploy/install.sh
#
#   Optional raw download (private repositories require authentication):
#   curl -fsSL -H "Authorization: Bearer ${GITHUB_TOKEN}" \
#     https://raw.githubusercontent.com/DaemonLee/daemon-nexus/main/deploy/install.sh -o install.sh
#   chmod +x install.sh && ./install.sh
# =============================================================================

set -e

INSTALL_DIR="${DAEMON_NEXUS_INSTALL_DIR:-./daemon-nexus}"
REPO_URL="${DAEMON_NEXUS_REPO_URL:-https://raw.githubusercontent.com/DaemonLee/daemon-nexus/main/deploy}"
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]:-$0}")" 2>/dev/null && pwd || true)"

AUTH_HEADER=()
if [ -n "${GITHUB_TOKEN:-}" ]; then
    AUTH_HEADER=(-H "Authorization: Bearer ${GITHUB_TOKEN}")
fi

echo ""
echo "╔══════════════════════════════════════════════════════════════╗"
echo "║               Daemon Nexus Self-Hosted Install               ║"
echo "╠══════════════════════════════════════════════════════════════╣"
echo "║  AI-powered enterprise management platform with:            ║"
echo "║  • Accounting, Sales, Purchasing, Inventory                 ║"
echo "║  • HR & Payroll (Malaysia: EPF, SOCSO, EIS, PCB)           ║"
echo "║  • LHDN e-Invoice (MyInvois) integration                   ║"
echo "║  • CRM, Projects, Manufacturing, Fixed Assets              ║"
echo "╚══════════════════════════════════════════════════════════════╝"
echo ""

# Check prerequisites
echo "Checking prerequisites..."

if ! command -v docker &> /dev/null; then
    echo "❌ Docker is not installed. Please install Docker first:"
    echo "   https://docs.docker.com/get-docker/"
    exit 1
fi

if ! docker compose version &> /dev/null 2>&1; then
    echo "❌ Docker Compose V2 is not available. Please update Docker."
    exit 1
fi

echo "✅ Docker & Docker Compose found"
echo ""

# Create install directory
echo "Installing to: ${INSTALL_DIR}"
mkdir -p "${INSTALL_DIR}"
cd "${INSTALL_DIR}"

# Use local files when running from a repository checkout; otherwise download them.
if [ -n "${SCRIPT_DIR}" ] && [ -f "${SCRIPT_DIR}/docker-compose.yml" ] && [ -f "${SCRIPT_DIR}/.env.example" ]; then
    echo "Using compose files from local checkout: ${SCRIPT_DIR}"
    cp "${SCRIPT_DIR}/docker-compose.yml" docker-compose.yml
    cp "${SCRIPT_DIR}/.env.example" .env.example
else
    echo "Downloading docker-compose.yml..."
    if ! curl -fsSL "${AUTH_HEADER[@]}" "${REPO_URL}/docker-compose.yml" -o docker-compose.yml; then
        echo "❌ Failed to download docker-compose.yml."
        echo "   The repository is private: clone it first or set GITHUB_TOKEN for authenticated raw access."
        exit 1
    fi

    echo "Downloading .env.example..."
    if ! curl -fsSL "${AUTH_HEADER[@]}" "${REPO_URL}/.env.example" -o .env.example; then
        echo "❌ Failed to download .env.example."
        echo "   The repository is private: clone it first or set GITHUB_TOKEN for authenticated raw access."
        exit 1
    fi
fi

# Generate .env if it doesn't exist
if [ ! -f .env ]; then
    echo "Generating .env with secure random password..."
    DB_PASS=$(openssl rand -base64 24 | tr -d '/+=' | head -c 32)
    CERT_PASS=$(openssl rand -base64 24 | tr -d '/+=' | head -c 32)
    cp .env.example .env
    # Portable in-place sed (works with both GNU sed and BSD/macOS sed)
    sed -i.bak "s/change_me_to_a_strong_password/${DB_PASS}/" .env && rm -f .env.bak
    sed -i.bak "s/change_me_to_a_strong_passphrase/${CERT_PASS}/" .env && rm -f .env.bak
    echo "✅ .env created with auto-generated database password and certificate passphrase"
else
    echo "⚠️  .env already exists, skipping (keeping your existing config)"
fi

echo ""
echo "Pulling Docker images from the registry configured in .env..."
echo "Note: Daemon Nexus does not publish official images yet."
echo "      Build and push the three images to your own registry, or retag local builds"
echo "      as \${DAEMON_NEXUS_IMAGE_PREFIX:-daemonnexus}/daemon-nexus-{api,migrator,web}."
if ! docker compose pull; then
    echo "❌ Unable to pull the required images."
    echo "   Update DAEMON_NEXUS_REGISTRY / DAEMON_NEXUS_IMAGE_PREFIX in .env to a registry"
    echo "   that contains daemon-nexus-api, daemon-nexus-migrator and daemon-nexus-web."
    exit 1
fi

echo ""
echo "Starting Daemon Nexus..."
docker compose up -d

echo ""
echo "Waiting for services to be ready..."
sleep 10

# Wait for API health check
MAX_WAIT=60
ELAPSED=0
while [ $ELAPSED -lt $MAX_WAIT ]; do
    if docker compose exec -T api curl -sf http://localhost:5000/health > /dev/null 2>&1; then
        break
    fi
    sleep 3
    ELAPSED=$((ELAPSED + 3))
    echo "  Waiting for API... (${ELAPSED}s)"
done

if [ $ELAPSED -ge $MAX_WAIT ]; then
    echo "⚠️  API took longer than expected to start. Check logs with:"
    echo "   cd ${INSTALL_DIR} && docker compose logs api"
else
    echo "✅ API is healthy"
fi

echo ""
echo "╔══════════════════════════════════════════════════════════════╗"
echo "║                 🎉 Daemon Nexus is running!                 ║"
echo "╠══════════════════════════════════════════════════════════════╣"
echo "║                                                             ║"
echo "║  Web App:  http://localhost                                 ║"
echo "║  API:      http://localhost:5000                            ║"
echo "║  Swagger:  http://localhost:5000/swagger                    ║"
echo "║                                                             ║"
echo "║  Login:    admin / 1q2w3E*                                  ║"
echo "║                                                             ║"
echo "║  ⚠️  Change the default password after first login!         ║"
echo "║                                                             ║"
echo "╠══════════════════════════════════════════════════════════════╣"
echo "║  Useful Commands:                                           ║"
echo "║  • View logs:     docker compose logs -f                    ║"
echo "║  • Stop:          docker compose down                       ║"
echo "║  • Update:        docker compose pull && docker compose up -d║"
echo "║  • Backup DB:     docker compose exec db pg_dump -U daemonnexus DaemonNexus║"
echo "╚══════════════════════════════════════════════════════════════╝"
echo ""
