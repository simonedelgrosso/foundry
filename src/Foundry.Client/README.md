# FoundryClient

This project was generated using [Angular CLI](https://github.com/angular/angular-cli) version 22.3.0.

## Development server

Start the local Foundry API using the [repository setup guide](../../README.md#local-development). Then run these commands from `src/Foundry.Client`.

```bash
npm ci
npm start
```

Open `http://localhost:4200/`. The client reloads when source files change. Its development proxy forwards `/api/**` requests to `http://localhost:5204`.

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

## Running unit tests

To execute unit tests with the [Vitest](https://vitest.dev/) test runner, use the following command:

```bash
npm test -- --watch=false
```

## Running end-to-end tests

Browser smoke tests exercise the Angular client and the local API against isolated SQL Server databases. See the [project editing](../../docs/development-log.md#2026-11-30--active-project-editing), [permanent project deletion](../../docs/development-log.md#2026-12-06--permanent-project-deletion), and [work item](../../docs/development-log.md#2026-12-08--project-work-items) checks in the development log.

## Additional Resources

For more information on using the Angular CLI, including detailed command references, visit the [Angular CLI Overview and Command Reference](https://angular.dev/tools/cli) page.
