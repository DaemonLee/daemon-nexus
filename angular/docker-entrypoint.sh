#!/bin/sh
# Daemon Nexus Web — Docker Entrypoint
# Injects runtime environment config (API_URL) into the Angular app at container start.

set -e

API_URL="${API_URL:-http://localhost:5000}"

# Write the dynamic environment config that Angular reads at startup
cat > /usr/share/nginx/html/dynamic-env.json <<EOF
{
  "production": true,
  "application": {
    "name": "Daemon Nexus"
  },
  "oAuthConfig": {
    "issuer": "${API_URL}/",
    "clientId": "DaemonNexus_App",
    "responseType": "code",
    "scope": "offline_access DaemonNexus",
    "requireHttps": false
  },
  "apis": {
    "default": {
      "url": "${API_URL}",
      "rootNamespace": "DaemonNexus"
    },
    "AbpAccountPublic": {
      "url": "${API_URL}/",
      "rootNamespace": "AbpAccountPublic"
    }
  }
}
EOF

echo "[Daemon Nexus Web] API_URL=${API_URL}"
echo "[Daemon Nexus Web] Config written to /usr/share/nginx/html/dynamic-env.json"

# Start Nginx
exec nginx -g "daemon off;"
