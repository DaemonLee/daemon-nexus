# Daemon Nexus — Deployment Guide

> **Source repository (private):** <https://github.com/DaemonLee/daemon-nexus>. Unauthenticated raw downloads are not available; clone the repository with an account that has access.

## Environments

| Environment | Purpose | URL Pattern |
|-------------|---------|-------------|
| Development | Local development | `localhost:4200` / `localhost:5000` |
| Staging | Pre-production testing | `staging.daemon-nexus.example.com` |
| Production | Live system | `daemon-nexus.example.com` |

---

## Prerequisites

- Docker & Docker Compose v2+
- Domain name(s) pointing to your server
- SSL certificate (auto-provisioned via Let's Encrypt in production config)

---

## Local Development

### Quick Start

```bash
cd daemon-nexus

# Start infrastructure (PostgreSQL + Redis)
docker compose up -d postgres redis

# Run database migrations
cd src/DaemonNexus.DbMigrator && dotnet run && cd ../..

# Start API
cd src/DaemonNexus.HttpApi.Host && dotnet run &

# Start Angular
cd angular && pnpm install && pnpm start
```

Or use the setup script:

```powershell
./setup-dev.ps1
```

### URLs

| Service | URL |
|---------|-----|
| Angular App | http://localhost:4200 |
| API | http://localhost:5000 |
| Swagger UI | http://localhost:5000/swagger |

**Default credentials:** `admin` / `1q2w3E*`

---

## Docker Development (Full Stack)

```bash
docker compose up -d
```

This starts all services including the Angular app at `http://localhost:4200`.

---

## Production Deployment

### 1. Server Preparation

```bash
# Install Docker
curl -fsSL https://get.docker.com | sh
sudo usermod -aG docker $USER

# Create application directory
sudo mkdir -p /opt/daemon-nexus
sudo chown $USER:$USER /opt/daemon-nexus
cd /opt/daemon-nexus
```

### 2. Configuration

```bash
# Copy production compose file and environment template
cp docker-compose.prod.yml /opt/daemon-nexus/
cp .env.example /opt/daemon-nexus/.env

# Edit environment variables with ACTUAL production values
nano /opt/daemon-nexus/.env
```

**Critical variables to set:**

| Variable | Description |
|----------|-------------|
| `DB_PASSWORD` | Strong PostgreSQL password (32+ chars) |
| `REDIS_PASSWORD` | Strong Redis password |
| `API_URL` | Public API URL (e.g., `https://api.daemon-nexus.com`) |
| `APP_HOST` | Angular app domain (e.g., `daemon-nexus.com`) |
| `API_HOST` | API domain (e.g., `api.daemon-nexus.com`) |
| `ACME_EMAIL` | Email for Let's Encrypt certificates |
| `REGISTRY` | Container registry (default `docker.io`); images must be built and pushed by you |
| `IMAGE_PREFIX` | Registry namespace for your own images (default `daemonnexus` is a placeholder; no official images are published) |

### 3. Deploy

```bash
cd /opt/daemon-nexus

# Pull the latest images from the registry configured in .env
# (Daemon Nexus publishes no official images; push your own builds first)
docker compose -f docker-compose.prod.yml pull

# Run database migrations
docker compose -f docker-compose.prod.yml run --rm migrator

# Start services
docker compose -f docker-compose.prod.yml up -d
```

### 4. Verify

```bash
# Check health
curl -sf https://api.daemon-nexus.com/health

# Check logs
docker compose -f docker-compose.prod.yml logs -f api

# Check all containers are running
docker compose -f docker-compose.prod.yml ps
```

---

## CI/CD Pipeline

The GitHub Actions workflow (`.github/workflows/deploy.yml`) handles:

1. **On Tag `v*`**: Build the `daemon-nexus-api`, `daemon-nexus-migrator`, and `daemon-nexus-web` Docker images → push to Docker Hub (when Docker Hub credentials are configured) → deploy to production over SSH. No official image channel is published; configure your own registry/secrets before using this workflow.

### Required GitHub Secrets

| Secret | Purpose |
|--------|---------|
| `DOCKERHUB_USERNAME` | Your Docker Hub username/org for the images you build (no official images are published) |
| `DOCKERHUB_TOKEN` | Docker Hub access token (Account Settings → Security → Access Tokens) |
| `DEPLOY_HOST` | Production server IP/hostname |
| `DEPLOY_USER` | SSH username for the production server |
| `DEPLOY_KEY` | SSH private key for the production server |

The deploy step also requires a `production` GitHub Environment configured on the repo (Settings → Environments), which the secrets above can be scoped to.

> This workflow is optional. Daemon Nexus does not currently publish official images, so leave it disabled until you have your own registry namespace and credentials configured.

### Release Process

```bash
# Create a release tag
git tag v1.0.0
git push origin v1.0.0

# This triggers: build → push images to your configured registry → deploy to production via SSH
```

---

## Database Management

### Migrations

Migrations are applied automatically by the `migrator` container during deployment. To apply manually:

```bash
docker compose -f docker-compose.prod.yml run --rm migrator
```

### Backup

```bash
# Manual backup
docker exec daemon-nexus-postgres pg_dump -U daemonnexus DaemonNexus | gzip > backup_$(date +%Y%m%d).sql.gz

# Automated daily backup (add to crontab)
0 2 * * * docker exec daemon-nexus-postgres pg_dump -U daemonnexus DaemonNexus | gzip > /opt/daemon-nexus/backups/daily_$(date +\%Y\%m\%d).sql.gz
```

### Restore

```bash
gunzip < backup_20260709.sql.gz | docker exec -i daemon-nexus-postgres psql -U daemonnexus DaemonNexus
```

---

## Monitoring

### Health Checks

- API: `GET /health` — returns 200 if healthy
- Angular: `GET /health` — Nginx returns 200
- PostgreSQL: `pg_isready` command
- Redis: `redis-cli ping`

### Logs

```bash
# All services
docker compose -f docker-compose.prod.yml logs -f

# Specific service
docker compose -f docker-compose.prod.yml logs -f api

# Last 100 lines
docker compose -f docker-compose.prod.yml logs --tail 100 api
```

### Resource Monitoring

```bash
docker stats
```

---

## Scaling

### Horizontal Scaling (API)

```yaml
# In docker-compose.prod.yml, add replicas:
api:
  deploy:
    replicas: 3
```

Traefik automatically load-balances across replicas.

### Database Scaling

For high-traffic deployments:
- Enable PostgreSQL read replicas
- Configure connection pooling (PgBouncer)
- Separate Redis instances for cache vs distributed events

---

## Troubleshooting

| Issue | Solution |
|-------|----------|
| API won't start | Check DB connection string, ensure PostgreSQL is healthy |
| Angular shows blank page | Verify `dynamic-env.json` has correct API URL |
| 502 Bad Gateway | API container crashed — check logs |
| Permission denied | Ensure docker volume permissions are correct |
| SSL certificate errors | Verify domain DNS, check Traefik ACME logs |
| Migration fails | Check migration logs, ensure DB user has create/alter permissions |
