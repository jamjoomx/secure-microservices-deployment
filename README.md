# Automated Secure Microservices Deployment

A multi-tier voting application (vote service, results service, PostgreSQL) containerized with **Docker Compose**, fronted by an **Nginx** reverse proxy, and deployed to remote VMs with fully automated **Ansible** playbooks — including OS hardening, firewall configuration, and secret management.

## Architecture

```
                 ┌────────────────────┐
  Client  ────►  │   Nginx (:80)      │
                 │  reverse proxy      │
                 └─────────┬──────────┘
                   /vote/  │  /results/
              ┌────────────┴────────────┐
              ▼                         ▼
      ┌───────────────┐         ┌────────────────┐
      │  vote-app      │         │  results-app    │
      │  (.NET, :8080) │         │  (.NET, :8081)  │
      └───────┬────────┘         └────────┬────────┘
              │                           │
              └───────────┬───────────────┘
                           ▼
                 ┌───────────────────┐
                 │  PostgreSQL         │
                 │  (internal network) │
                 └───────────────────┘
```

- `frontend` network: nginx ↔ app services
- `backend` network: app services ↔ db (marked `internal: true` — the database is **not reachable from outside the Docker network**, only from the app containers)
- DB password is injected via **Docker secrets**, never as a plain environment variable

## Repository Structure

```
.
├── docker-compose.yml       # Voting app stack: nginx, vote-app, results-app, postgres
├── nginx/nginx.conf          # Reverse proxy + path-based routing + security headers
├── app/
│   ├── vote/                 # Vote service (.NET 8 minimal API)
│   └── results/               # Results service (.NET 8 minimal API)
├── secrets/
│   └── db_password.txt.example
└── ansible/
    ├── inventory.ini          # Target VM inventory
    ├── playbook.yml            # Orchestrates roles below
    ├── requirements.yml        # External collections (community.docker, community.general)
    └── roles/
        ├── docker/            # Installs & configures Docker Engine + Compose plugin
        └── app/                # Syncs app code, generates secrets, starts stack, configures UFW
```

## Getting Started

### 1. Local run (Docker Compose)
```bash
cp secrets/db_password.txt.example secrets/db_password.txt
# edit secrets/db_password.txt with a real password (this file is gitignored)

docker compose up -d --build
curl http://localhost/vote/health
curl http://localhost/results/health
```

### 2. Remote automated deployment (Ansible)
```bash
cd ansible
ansible-galaxy collection install -r requirements.yml
ansible-playbook -i inventory.ini playbook.yml
```

The `app` role will:
1. Sync the compose stack to `/opt/voting-app` on each target VM
2. Auto-generate a strong random DB password on first run (never overwrites an existing one)
3. Pull images and start the stack with `docker compose`
4. Lock down the firewall with UFW — only SSH (22) and HTTP (80) are allowed

## Security Practices Applied
- **No plaintext secrets in compose files** — DB password delivered via Docker secrets.
- **Network segmentation** — the `backend` network is `internal`, isolating the database from the public-facing network.
- **Least-privilege containers** — both .NET services run as non-root users inside their images.
- **Host hardening via Ansible** — UFW enabled with a default-deny policy, unattended security updates enabled.
- **Idempotent secret generation** — Ansible only generates the DB password once; subsequent runs never overwrite it.

## License
MIT
