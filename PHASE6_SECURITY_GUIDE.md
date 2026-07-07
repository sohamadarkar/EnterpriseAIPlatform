# Phase 6 — Enterprise Security Guide

This phase adds security controls and a Security Center.

## Added

- Security Center tab
- Security policy inventory
- Security scanner
- PII redaction
- Secret-like content detection
- Prompt injection risk scanning
- Privacy boundary detection
- Compliance controls dashboard
- Security dashboard endpoint

## New APIs

```text
GET  /api/security/policies
POST /api/security/scan
GET  /api/security/dashboard
GET  /api/security/compliance
```

## Demo flow

1. Open Security Center.
2. Run the default scan.
3. Show prompt injection + privacy finding.
4. Show redacted email.
5. Open Security Policies.
6. Open Compliance Controls.
7. Explain that this maps to DLP, Key Vault, audit, RBAC and enterprise governance.
