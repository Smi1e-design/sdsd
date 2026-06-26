# Deployment Guide

1. Copy environment-specific secrets into runtime configuration for JWT, PostgreSQL, Redis, RabbitMQ, and S3.
2. Restore and build the solution with `dotnet restore Maza.slnx` and `dotnet build Maza.slnx`.
3. Install frontend dependencies in [src/Frontend/package.json](/C:/Users/user/Desktop/Restaurant/src/Frontend/package.json) and build with `npm install` and `npm run build`.
4. Start local infrastructure with [infrastructure/docker/docker-compose.yml](/C:/Users/user/Desktop/Restaurant/infrastructure/docker/docker-compose.yml).
5. Apply the initial SQL schema from [seed/sql/001_initial_schema.sql](/C:/Users/user/Desktop/Restaurant/seed/sql/001_initial_schema.sql).
6. Seed demo data from [seed/sql/002_seed_sample_data.sql](/C:/Users/user/Desktop/Restaurant/seed/sql/002_seed_sample_data.sql).
7. Publish API, frontend, and admin images, then route traffic through [infrastructure/nginx/nginx.conf](/C:/Users/user/Desktop/Restaurant/infrastructure/nginx/nginx.conf).

