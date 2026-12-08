# ADR-007 — Local owner authentication

- **Status:** Accepted
- **Date:** 2026-12-08
- **Scope:** Foundry.Api, Foundry.Infrastructure, Foundry.Client

## Context

Foundry has one private owner. The developer wants to learn how to provision and recover a local account, manage sessions, and secure the existing API. The deployment targets are GitHub Pages for Angular and MonsterASP.NET for the API, using their default HTTPS hostnames.

## Decision

- Use ASP.NET Core Identity with SQL Server for the local owner account, password hashing, and account lockout. An interactive command creates or recovers the account after migration. The owner chooses a username and may rename the existing account when setting its password. Sign-in requires the configured username, matched case-insensitively, and a password of 15 to 128 characters. Public registration and password recovery endpoints are absent.
- Issue opaque, cryptographically random session tokens instead of relying on cross-site cookies. SQL Server stores each token's SHA-256 digest, owner ID, Identity security stamp, and expiration. Each authenticated request checks the session and current security stamp. Sessions expire one hour after login and have no refresh token.
- Logout removes the current session on the server. Administrative password recovery rotates the security stamp and clears lockout in the same Identity update. Earlier sessions fail on their next request.
- The default API authorization policy requires a valid owner session. Angular stores the token in memory and attaches it only to Foundry API requests. A page refresh requires sign-in again. Angular uses hash-based routes so GitHub Pages can load a project bookmark through the static entry page.
- In production, Angular requires an explicit HTTPS API origin before sending credentials. The API rejects cleartext requests outside Development and permits browser calls from the configured GitHub Pages HTTPS origin through CORS. The server verifies the owner session on every protected request.
- The planned public demo shares the UI and uses fictional data in memory. It simulates supported mutations without backend calls and restores the initial state on page refresh.

## Alternatives considered

An external identity provider would manage the owner's credentials and recovery. A local account makes those flows part of the learning scope. ASP.NET Core Identity's built-in bearer tokens can expire without a database read for every request. Server-side session storage allows Foundry to revoke a single session immediately and invalidate all sessions during password recovery.

## Consequences

The application adds Identity tables and an owner session table to its database. Authenticated requests perform a session lookup. An administrator with database access is responsible for owner recovery. Deployment and the public demo will be verified separately.
