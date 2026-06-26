# Production Checklist

- Replace placeholder JWT signing key and store secrets in a vault.
- Enforce HTTPS, HSTS, secure cookies, and trusted proxy headers.
- Finalize OAuth credentials for Google, Apple, and Telegram login.
- Configure PostgreSQL backups, PITR, and retention policy.
- Enable Redis persistence strategy appropriate for OTP and caching durability.
- Provision RabbitMQ users, vhosts, TLS, and dead-letter policies.
- Connect S3-compatible media storage and signed URL strategy.
- Add rate limiting, WAF rules, and abuse monitoring around auth endpoints.
- Publish Prometheus metrics and Grafana dashboards for API, DB, cache, and queues.
- Run load tests for search, venue pages, assistant suggest, and bookings.

