# Formateur AI 🎓🤖

An **AI-powered e-learning platform** where lifelike **Anam.ai avatar trainers** present modules and
answer learners' questions **out loud**. Built as a full-stack project:

| Layer | Tech | Folder |
|-------|------|--------|
| **Frontend** | Angular 21 (standalone, signals, Material 21, SCSS) | [`frontend/`](./frontend) |
| **Backend** | .NET 8 Web API (C#), EF Core, **SQLite** | [`backend/`](./backend) |
| **AI** | Anam.ai avatar sessions + OpenAI chat (JSON, server-proxied) | `backend` → `AiController` |

---

## 📸 Screens

> Images are served from `raw.githubusercontent.com/HamzaSry1/Formateur-AI/**main**/…`.
> Save each screenshot into [`docs/screenshots/`](./docs/screenshots) with the exact **lowercase**
> filename below (GitHub is case-sensitive), then commit &amp; push.
>
> If your default branch is `master` (not `main`), do one find-and-replace: `/main/` → `/master/`.

### 🏠 Home &nbsp;·&nbsp; `public`
Animated hero — *"Welcome to Formateur AI — learn from AI trainers, out loud."* — with live stats,
the category grid and featured formations.

![Home](https://raw.githubusercontent.com/HamzaSry1/Formateur-AI/main/docs/screenshots/IndexPage.png)

### 📚 Categories &nbsp;·&nbsp; `public`
*Explore Categories* — browse the four fields (Marketing digital, Software development,
Network &amp; security, Finance) as gradient cards showing each formation count.

![Categories](https://raw.githubusercontent.com/HamzaSry1/Formateur-AI/main/docs/screenshots/CategoriePage.png)

### 🎓 Formations &nbsp;·&nbsp; `public`
*Browse Formations* — filter courses by category and difficulty; each card shows the AI trainer,
level, duration and tech stack.

![Formations](https://raw.githubusercontent.com/HamzaSry1/Formateur-AI/main/docs/screenshots/FormationsPages.png)

### 📖 Formation detail &nbsp;·&nbsp; `public`
Objectives (*What you'll learn*), technologies, prerequisites and sessions — plus the
**AI-trainer panel** with **Start AI session**.

![Formation detail](https://raw.githubusercontent.com/HamzaSry1/Formateur-AI/main/docs/screenshots/MySessionPages.png)

### 🤖 AI Trainers &nbsp;·&nbsp; `public`
The Anam.ai avatar trainers (Alice, Bob, Carole, David) with bio, expertise, avatar model
and the courses each one teaches.

![AI Trainers](https://raw.githubusercontent.com/HamzaSry1/Formateur-AI/main/docs/screenshots/TrainerPage.png)

### 🗣️ Live AI session &nbsp;·&nbsp; `sign-in`
The **real Anam.ai avatar streaming live** — *"Listening — just speak"* — with mic mute /
end-call controls and a live conversation transcript.

![Live AI avatar session](https://raw.githubusercontent.com/HamzaSry1/Formateur-AI/main/docs/screenshots/TrainerSpekingPage.png)

### 👥 Sessions &nbsp;·&nbsp; `sign-in`
*Learning Sessions* — active sessions, average progress and enrolled-learner stats, with a
progress bar per running class.

![Sessions](https://raw.githubusercontent.com/HamzaSry1/Formateur-AI/main/docs/screenshots/SessionPage.png)

### 🎒 My Courses &nbsp;·&nbsp; `sign-in`
The signed-in learner's dashboard: overall-progress ring and enrolled sessions (empty state shown).

![My Courses](https://raw.githubusercontent.com/HamzaSry1/Formateur-AI/main/docs/screenshots/SessionFormatioPage.png)

### 🛡️ Admin panel &nbsp;·&nbsp; `admin`
*Manage everything* — tabbed CRUD for Categories, Formations, AI Trainers, Sessions and Users
(tables + create/edit dialogs + delete).

![Admin panel](https://raw.githubusercontent.com/HamzaSry1/Formateur-AI/main/docs/screenshots/PanelAdminPage.png)

### 🔐 Login &nbsp;·&nbsp; `public`
Split-screen sign-in (email **or** username), with demo credentials shown.

![Login](https://raw.githubusercontent.com/HamzaSry1/Formateur-AI/main/docs/screenshots/LoginPage.png)

### 📝 Register &nbsp;·&nbsp; `public`
Create-account split screen.

![Register](https://raw.githubusercontent.com/HamzaSry1/Formateur-AI/main/docs/screenshots/RegisterPage.png)

---

## 🗂️ Domain

```
Categorie 1───* Formation 1───* Session *───* AppUser (learner)
                   │                 │
                   └──> Formateur <──┘   (AI trainer: avatarModel / voiceId / llmId / systemPrompt)
```

Seed data ships with 4 categories (**Marketing digital, Software development, Network & security,
Finance**), 13 formations, 4 AI trainers (Alice, Bob, Carole, David), 5 learners and 2 sessions per
formation.

---

## 🚀 Quick start

### 1) Backend — .NET 8 API (SQLite)

```bash
cd backend/FormateurAI
dotnet run
```

- The database (`app.db`) is **created and seeded automatically** on first run.
- Swagger UI (dev): **https://localhost:7199/swagger**
- API base URL: **https://localhost:7199/api** (HTTPS) or **http://localhost:5048/api** (HTTP)

> No EF migration step is required — the schema is created on startup via `EnsureCreated`.

> ⚠️ **Upgrading from an earlier version?** The auth/video columns changed the schema. The API
> **auto-detects an outdated `app.db` and recreates it once** on startup — no manual step needed.
> (Delete `app.db` yourself only if you want a hard reset.)

### 2) Frontend — Angular 21

```bash
cd frontend
npm install     # already installed if you received node_modules
npm start       # ng serve → http://localhost:4200
```

The app runs **out of the box on local mock data** (no backend needed), so you can explore it
immediately. See *Connecting the two* below to switch to the live API.

### 🔐 Sign in

There's a full **login / register** system backed by the Users table. Demo account (works in both
mock and API mode):

```
email:    jdupont@example.com
password: password123
```

Other seeded logins: `msmith@…`, `lgarcia@…`, `pchen@…`, `nkhan@…` (all `password123`), or register
a new account. `/my-courses` is protected by the auth guard and shows the signed-in learner's sessions.

---

## 🔌 Connecting the frontend to the live API

The frontend never references the mock/real toggle in components — it reads
`environment.useMockData` inside each service.

- `frontend/src/environments/environment.development.ts` → used by `ng serve`
  (default `useMockData: true`).
- `frontend/src/environments/environment.ts` → used by `ng build --configuration production`
  (`useMockData: false`, points at `https://localhost:7199/api`).

To consume the running backend during development, set `useMockData: false` in
`environment.development.ts`. CORS for `http://localhost:4200` is already enabled on the API.

---

## 🧠 AI integration (Anam.ai + OpenAI)

The backend exposes two AI endpoints that return **plain JSON** for Angular to consume:

| Endpoint | Purpose |
|----------|---------|
| `POST /api/ai/session` | Create an Anam.ai avatar session (token + avatar/voice/LLM config) for a trainer |
| `POST /api/ai/chat`    | Ask a trainer a question — proxied to OpenAI, reply returned as JSON |

### Live interactive avatar (real Anam.ai)

The `AiTrainerPanel` uses the official **`@anam-ai/js-sdk`**. Clicking **Start AI session**:
1. the browser asks the backend (`POST /api/ai/session`) for a **short-lived Anam session token**
   (the backend calls Anam with your secret key — the key never reaches the browser);
2. the SDK streams the **live avatar** into a `<video>` element via WebRTC;
3. the mic is enabled automatically — **speak** and the persona answers out loud, or **type** a
   question (`sendUserMessage`). The live transcript is shown, with mic-mute and end-call controls.

**Put your keys in `backend/FormateurAI/appsettings.Local.json`** (git-ignored — never commit keys):

```json
{
  "Anam":   { "ApiKey": "your-anam-key" },
  "OpenAI": { "ApiKey": "sk-...", "Model": "gpt-4o-mini" }
}
```

Trainers are seeded with real Anam persona IDs (Cara `cara-4` avatar/voice/LLM); give each trainer
your own `avatarId` via the API/DB to use custom avatars (e.g. your "SRAIDI Hamza" persona).

**Without a valid Anam key the API still works** — it returns a mock token and the panel falls back to
a looping demo avatar video + OpenAI-style text Q&A, so nothing breaks. Requires the frontend in
**real-API mode** (`environment.development.ts` → `useMockData: false`, already set) with the backend running.

> 🎤 The mic needs a secure context — `http://localhost` counts as secure, so no HTTPS setup is needed in dev.

---

## 📚 REST endpoints

Base: `https://localhost:{port}/api`

| Resource | Routes |
|----------|--------|
| Auth | `POST /auth/register`, `POST /auth/login`, `GET /auth/me` (Bearer token) |
| Categories | `GET/POST /categories`, `GET/PUT/DELETE /categories/{id}` |
| Formateurs | `GET/POST /formateurs`, `GET/PUT/DELETE /formateurs/{id}` |
| Formations | `GET/POST /formations`, `GET/PUT/DELETE /formations/{id}`, `POST /formations/{id}/assign-formateur/{formateurId}` |
| Sessions | `GET/POST /sessions`, `GET/PUT/DELETE /sessions/{id}`, `POST /sessions/{id}/add-user/{userId}`, `DELETE /sessions/{id}/remove-user/{userId}` |
| Users | `GET/POST /users`, `GET/PUT/DELETE /users/{id}` |
| AI | `POST /ai/session`, `POST /ai/chat` |

All responses are JSON (camelCase). Entities are returned as **DTOs** with controlled, cycle-free nesting.

---

## ✅ Build & verify

```bash
# Backend
cd backend/FormateurAI && dotnet build

# Frontend (both configurations compile cleanly)
cd frontend && ng build --configuration development
cd frontend && ng build --configuration production
```

---

## 🧭 Frontend structure

```
src/app/
  core/       models, services (ApiService + one per entity), interceptors, guards, utils, mock store
  shared/     reusable components, layouts (navbar + footer), pipes, animations
  features/   home, categories, formations, sessions, trainers, my-courses, not-found
```

Highlights: fixed glassmorphism navbar (no sidebar), dark/light theme persisted to `localStorage`,
global search, route + card-stagger animations, skeleton loaders, and empty/error states on every
list and detail page.
