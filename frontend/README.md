# Formateur AI — Frontend (Angular 21)

Standalone Angular 21 app (signals, Material 21, SCSS, functional routing/guards/interceptors)
for the **Formateur AI** e-learning platform. Consumes the .NET 8 API in `../backend`.

## Run

```bash
npm install
npm start          # ng serve → http://localhost:4200
```

By default `ng serve` uses **mock data** (`environment.development.ts` → `useMockData: true`), so the
app runs without the backend. Set `useMockData: false` to consume the live API at
`http://localhost:5048/api`.

## Build

```bash
ng build --configuration development
ng build --configuration production   # compiles cleanly within budgets
```

## Architecture

```
src/app/
  core/       models · services (generic ApiService + one per entity) · interceptors · guards · utils · mock store
  shared/     components (cards, avatar, progress ring, states, AI panel) · layouts · pipes · animations
  features/   home · categories · formations · sessions · trainers · my-courses · not-found
```

- **Services own the mock/real switch** via `environment.useMockData`; components depend only on
  entity services.
- Every list/detail page handles **loading (skeletons) → empty → error** states.
- Theme (dark/light) is persisted to `localStorage`; a no-flash script applies it before first paint.
- `authGuard` is a placeholder `CanActivateFn` (always allows) wired onto `/my-courses`.

See the [root README](../README.md) for the full stack, endpoints and AI integration.
