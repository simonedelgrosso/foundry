# FoundryClient

This project was generated using [Angular CLI](https://github.com/angular/angular-cli) version 22.3.0.

## Development server

Start the local Foundry API using the [repository setup guide](../../README.md#local-development). Then run these commands from `src/Foundry.Client`.

```bash
npm ci
npm start
```

Open `http://localhost:4200/`. The client reloads when source files change. Its development proxy forwards `/api/**` requests to `http://localhost:5204`.

Choose the owner username and password with the [repository setup guide](../../README.md#local-development) before signing in. The session is kept in memory and a page refresh requires another sign-in.

## Interactive demo

Run `npm ci` and `npm start`, then open `http://localhost:4200/#/demo`. You can also choose **Try the demo** on the sign-in page. The demo runs without the API or SQL Server. Changes are shared across demo screens for the life of the page and reset on refresh. On a GitHub Pages project site, the demo entry is `/foundry/#/demo`.

## Code scaffolding

Angular CLI includes powerful code scaffolding tools. To generate a new component, run:

```bash
ng generate component component-name
```

For a complete list of available schematics (such as `components`, `directives`, or `pipes`), run:

```bash
ng generate --help
```

## Building

To build the project run:

```bash
npm run build
```

This will compile your project and store the build artifacts in the `dist/` directory. By default, the production build optimizes your application for performance and speed.

## Production build

Set the `foundry-api-origin` meta tag in the generated `index.html` to the MonsterASP.NET HTTPS origin, with no trailing slash or path. An empty value uses relative API URLs on loopback. Outside loopback, the client requires an explicit API origin before sending sign-in requests. This origin is public configuration.

For a GitHub Pages project site, build with its repository path as the base href, for example `npm run build -- --base-href /foundry/`. Publish the generated browser output. URLs such as `/foundry/#/projects/42` use the static entry page and resume after sign-in.

## Running unit tests

To execute unit tests with the [Vitest](https://vitest.dev/) test runner, use the following command:

```bash
npm test -- --watch=false
```

## Running end-to-end tests

Owner-workspace browser smoke tests exercise the Angular client and the local API against isolated SQL Server databases. See the [project editing](../../docs/development-log.md#2026-11-30--active-project-editing), [permanent deletion](../../docs/development-log.md#2026-12-06--permanent-project-deletion), [work item](../../docs/development-log.md#2026-12-08--project-work-items), and [owner authentication](../../docs/development-log.md#2026-12-08--local-owner-authentication) checks in the development log.

The [demo smoke test](../../docs/development-log.md#2026-12-09--interactive-browser-demo) ran the production client with the API stopped and confirmed that demo changes reset after a refresh.

## Additional Resources

For more information on using the Angular CLI, including detailed command references, visit the [Angular CLI Overview and Command Reference](https://angular.dev/tools/cli) page.
