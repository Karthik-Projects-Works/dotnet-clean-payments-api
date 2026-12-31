# Security Policy

This repository is an educational sample, not a production payment gateway. It must not process real payments or store real financial data.

## Reporting vulnerabilities

If you identify a security problem, use GitHub's private vulnerability reporting option in the repository's Security tab if available. Otherwise, contact the maintainer privately via the profile linked in [README.md](README.md). Do not publish sensitive findings or credentials in an issue or pull request.

Please include the affected version, a minimal reproduction using synthetic data, and the potential impact. Avoid testing any third-party or production system.

## Safe configuration

- Generate a unique JWT signing key (at least 32 bytes) and operator credentials for each environment. Store them outside source control.
- Never reuse demonstration or historical sample credentials.
- Use current supported .NET patches and review NuGet security advisories.
- Before adapting this sample for production, independently assess authentication, authorization, concurrency, database durability, audit logs, backups, and payment-related compliance.
