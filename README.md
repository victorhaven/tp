# tp

## 1. AI Context Directives

* **Selective Reading**: [AGENTS.md](./AGENTS.md) holds the always-on core rules; read only the English primary documents from the **Document Index** below that are relevant to the current instruction. Never read `docs/ko/**` for context gathering.
* **Documentation & Decision Sync**: Before creating, updating, or deleting any documentation or recording settled conversation decisions, read [docs/ai-principles.md](./docs/ai-principles.md) and update the English primary docs in place. Do **not** update `docs/ko/**` unless explicitly requested by the user.
* **Living Feature Specifications (`docs/specs/**`)**: Always read every relevant specification listed in Section 2.2 before planning or implementing a feature, and keep Section 2.2 synchronized whenever a spec is added or removed.
* **Project Scripts (`scripts/**`)**: Check Section 2.3 before writing one-off checks, keep Section 2.3 synchronized whenever a script is added or removed, and add `--help` to any script that accepts arguments.

---

## 2. Document Index

### 2.1 Development Guidelines

| Document | Scope & When to Read |
| :--- | :--- |
| [docs/overview.md](./docs/overview.md) | **Project Overview & Specifications**: Read when checking target platform, portrait orientation, long-term live-service goals, monster enhancement concept, Unity 6 / URP setup, 2D graphics, UI Toolkit standard, or multi-language scope. |
| [docs/ai-principles.md](./docs/ai-principles.md) | **AI-Driven Development & Documentation Principles**: Read when evaluating trade-offs against official standards, recording settled conversation decisions, syncing docs with work changes, or handling on-demand Korean translation sync. |
| [docs/architecture.md](./docs/architecture.md) | **Project Architecture**: Read when designing or implementing MVP (`Core` ↔ `UnityWorld`), checking boundary/audio/window rules, staging unidirectional bootstrap roots, or implementing live-service save persistence and migrations. |
| [docs/implementation.md](./docs/implementation.md) | **Implementation Guidelines**: Read when writing or refactoring C# code, wiring manual DI, using the `Id` struct, authoring UI Toolkit controls/SFX/mobile portrait UX, managing async/event lifecycles, optimizing hot-path allocations, or logging via `ILogger`. |
| [docs/resources.md](./docs/resources.md) | **Resources & Scene Transition Principles**: Read when working with Addressables, typed asset references, handle lifecycles, group packaging, third-party asset internalization, or scene transitions. |
| [docs/game-data.md](./docs/game-data.md) | **Game Data Principles**: Read when introducing, authoring, or validating external `GameData` tables and static integrity checks. |
| [docs/localization.md](./docs/localization.md) | **Localization Principles**: Read when configuring Unity 6 Localization (`com.unity.localization`), UI Toolkit bindings, localized fonts/assets, or runtime language switching. |
| [docs/verification.md](./docs/verification.md) | **Verification & Quality Criteria**: Read when writing or running EditMode TDD / PlayMode integration tests, verifying runtime visuals and console output, auditing self-documentation and naming quality, or checking completion criteria. |
| [docs/commit-convention.md](./docs/commit-convention.md) | **Commit Message Convention**: Read when creating Git commits or proposing commit messages. |

### 2.2 Living Feature Specifications

| Specification | Scope & When to Read |
| :--- | :--- |
| [docs/specs/title-screen.md](./docs/specs/title-screen.md) | **Title Screen Specification**: Read when changing the Boot-to-Title entry flow, transparent full-screen Start button, blinking localized Start prompt, top-right Menu button, Menu button click SFX, Safe Area placement, bottom-right app version display, or Title BGM playback. |
| [docs/specs/home-screen.md](./docs/specs/home-screen.md) | **Home Screen Specification**: Read when changing the `Home` scene overlay, top-right Menu button, Home-scene-scoped `WindowStack` and SFX handling, or deferred `Home` scope. |
| [docs/specs/menu-window.md](./docs/specs/menu-window.md) | **Menu Window Specification**: Read when changing `MenuWindow` layout, controls, open/close behavior, or deferred scope. |
| [docs/specs/language-window.md](./docs/specs/language-window.md) | **Language Window Specification**: Read when changing `LanguageWindow` layout, initial language options, selection styling, open/close behavior, or deferred runtime scope. |

### 2.3 Project Scripts

| Script | Scope & Usage |
| :--- | :--- |
| [scripts/verify-hygiene.py](./scripts/verify-hygiene.py) | **Repository Hygiene Gate**: Run `python3 scripts/verify-hygiene.py` (exit `0` on pass; see `--help`) to verify `git diff HEAD --check`, LF/EOF newlines, Unity `.meta`/GUID pairing & uniqueness, vendor immutability, forbidden C# patterns, and `README.md` links. Pass `--check-ko-parity` only during explicit `docs/ko/**` sync to also check `docs/**` ↔ `docs/ko/**` structural parity. |
