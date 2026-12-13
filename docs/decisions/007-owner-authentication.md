# ADR-007 — Local owner authentication

- **Status:** Accepted
- **Date:** 2026-12-08
- **Last updated:** 2026-12-13
- **Scope:** Foundry.Api, Foundry.Infrastructure, Foundry.Client

## Context

Foundry has one private owner. The developer wants to learn how to provision and recover a local account, manage sessions, and secure the existing API. The deployment targets are GitHub Pages for Angular and MonsterASP.NET for the API, using their default HTTPS hostnames.

## Decision

- Use ASP.NET Core Identity with SQL Server for the local owner account, password hashing, and account lockout. The interactive command creates or recovers the account after migration and requires a password of 15 to 128 characters. The owner chooses a username and may rename the existing account when setting its password. Sign-in checks the configured username case-insensitively and verifies the stored password through Identity. The login request validation accepts nonblank usernames of up to 256 characters and nonblank passwords of up to 128 characters. Public registration and password recovery endpoints are absent.
- Issue opaque, cryptographically random session tokens instead of relying on cross-site cookies. SQL Server stores each token's SHA-256 digest, owner ID, Identity security stamp, and expiration. Each authenticated request checks the session and current security stamp. Sessions expire one hour after login and have no refresh token.
- Logout removes the current session on the server. Administrative password recovery rotates the security stamp and clears lockout in the same Identity update. Earlier sessions fail on their next request.
- The API fallback authorization policy requires a valid owner session. Login and the Development-only OpenAPI endpoint explicitly allow anonymous access. Angular stores the token in memory and attaches it only to Foundry API requests that use the owner session. A page refresh requires sign-in again. Angular uses hash-based routes so GitHub Pages can load a project bookmark through the static entry page.
- The hosted Angular client requires an explicit HTTPS API origin before sending credentials. With the origin unset, the hosted landing page offers the demo without an owner sign-in form. The API rejects cleartext requests outside Development and permits browser calls from the configured GitHub Pages HTTPS origin through CORS. The server verifies the owner session on every protected request.
- The interactive demo shares the UI on anonymous routes and uses fictional data in memory. It simulates supported mutations without backend calls and restores the initial state on page refresh. See [ADR-006](006-angular-client-architecture-and-theming.md#consequences).

## Alternatives considered

An external identity provider would manage the owner's credentials and recovery. A local account makes those flows part of the learning scope. ASP.NET Core Identity's built-in bearer tokens can expire without a database read for every request. Server-side session storage allows Foundry to revoke a single session immediately and invalidate all sessions during password recovery.

## Consequences

The application adds Identity tables and an owner session table to its database. The API's `OwnerAuthentication` service uses Identity for owner credentials and Infrastructure's `OwnerSessionStore` for session persistence and lookup. An administrator with database access is responsible for owner recovery.

The [development log](../development-log.md#2026-12-08--local-owner-authentication) records local verification of owner authentication. The [GitHub Pages preparation](../development-log.md#2026-12-13--github-pages-demo-preparation) verified the standalone demo under the repository path and the landing page with an unset API origin. Hosted verification is pending.
