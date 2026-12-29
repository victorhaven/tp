# Agent Bootstrap Directive

## 1. Scope & Project Essentials

* **Scope & Approval Discipline**: When asked for an opinion, review, analysis, or plan revision, respond strictly within that scope without modifying code or Unity assets until instructed to implement.
* **Project Essentials**: `tp` (`VictorHaven.TP.Client`), Unity 6 (`6000.7.0f1`), URP 2D, Mobile Portrait (`9:16`), UI Toolkit (`UIElements`) only (no uGUI), monster enhancement concept, long-term live service.

## 2. Core Architecture & Coding Rules (Always-On Summary)

* **MVP Split**: `Core` (pure C#, zero `UnityEngine`/`UnityEditor`/`Debug` refs) ↔ `UnityWorld` (Views, adapters, composition).
* **Unidirectional Bootstrap**: `Starter` (`DontDestroyOnLoad` strictly limited to `TransitionCover` and `BootFallbackCamera`) → `Bootstrapper` (session state + `SceneTransitioner`) → `*SceneLoader` (assembles & disposes scene-scoped `WindowStack`, audio players, UI SFX handlers, Presenters, Views).
* **DI & Style**: Manual DI, pure C# by default (`MonoBehaviour` only for Inspector refs/lifecycle), fail-fast preconditions and required `[SerializeField]`/UXML lookups, no speculative `UnityWorld` interfaces, top-level type name matches filename 1:1.
* **Async & Hygiene**: Use `Task` (`Core`) / `Awaitable` (`UnityWorld`); prohibit `StartCoroutine`, `Task.Run`, `TODO` comments, and `What`/`How` comments (English last-resort `Why` comments only).
* **UI & Vendor Isolation**: Use standard UI Toolkit controls (`ui:Button`, `ui:Toggle`), constrain critical UI to `Screen.safeArea`, keep vendor roots (`Assets/Layer Lab/`, `Assets/Plugins/`) strictly immutable, and internalize used sprites into owning `Assets/UI/<Feature>/Sprites/` + `SpriteAtlasV2`.

## 3. Tooling & Context Efficiency

* **Unity CLI Only**: Use `unity` CLI (`unity recompile`, `unity test`, `unity cmd`, `unity status`) for all Unity Editor operations; Unity MCP is not used.
* **Search Exclusions**: Exclude `VictorHaven.TP.Client/Assets/Layer Lab/` (15,600+ vendor files) from broad searches and scans.
* **Session Hygiene**: After completing a feature unit or accumulating Game View screenshot captures, recommend `/compact` or a fresh session so images and prior logs are not resent every turn.

## 4. On-Demand Document Routing

Do **not** pre-read `README.md` or unrelated `docs/*.md` on every task. Read only the relevant English primary doc(s):

| Need | Primary Document |
| :--- | :--- |
| Feature behavior, controls, settled decisions | Relevant `docs/specs/<topic>.md` (check [README.md](./README.md) only to discover specs/scripts) |
| MVP boundaries, bootstrap, `WindowStack`, persistence | [docs/architecture.md](./docs/architecture.md) |
| Detailed C# / DI / `Id` / UI Toolkit / async / logging | [docs/implementation.md](./docs/implementation.md) |
| Addressables, `SpriteAtlasV2`, internalization, scene transitions | [docs/resources.md](./docs/resources.md) |
| External `GameData` tables (upon intro) | [docs/game-data.md](./docs/game-data.md) |
| Unity 6 Localization (`com.unity.localization`) & runtime language switching | [docs/localization.md](./docs/localization.md) |
| Verification criteria & convergence runbook | [docs/verification.md](./docs/verification.md), [.agents/skills/verify-convergence/SKILL.md](./.agents/skills/verify-convergence/SKILL.md) |
| Documentation authoring & on-demand Korean sync rules | [docs/ai-principles.md](./docs/ai-principles.md) |
| Git commit messages (Korean Conventional Commits) | [docs/commit-convention.md](./docs/commit-convention.md) |

## 5. Documentation Policy (English Single Source of Truth)

* Update **only** English primary docs (`AGENTS.md`, `README.md`, `docs/**`) when conversation decisions or implementation changes affect specs, rules, or adopted-system status.
* Keep `docs/specs/**` focused on behavioral contracts, UX intent, settled decisions (`Why`), and deferred scope—do not mirror pixel sizes, HEX colors, asset inventories, import settings, or internal event mechanics readable from source/assets.
* **Never read `docs/ko/**` for context gathering**, and do **not** update `docs/ko/**` unless the user explicitly requests a Korean translation sync.

## 6. Verification & Handover

Run applicable deterministic gates before completing implementation or refactoring tasks:

* `unity recompile --project-path VictorHaven.TP.Client --strict --format json`
* `unity test VictorHaven.TP.Client --mode EditMode --format json -o /tmp/tp-editmode.xml` (or `unity cmd test run --mode editor` when the Editor is open)
* `unity test VictorHaven.TP.Client --mode PlayMode --format json -o /tmp/tp-playmode.xml` (or `unity cmd test run --mode playmode --async-tests true`: targeted `--filter` for inner-loop iterations and localized changes; full suite once post-audit for shared-infrastructure changes or pre-commit milestones — see [docs/verification.md](./docs/verification.md))
* `python3 scripts/verify-hygiene.py` (add `--check-ko-parity` only during explicit `docs/ko/**` sync)

Follow [.agents/skills/verify-convergence/SKILL.md](./.agents/skills/verify-convergence/SKILL.md) and [docs/verification.md](./docs/verification.md) to reach `0` unresolved violations; report completion concisely via observable results and Unity Editor check points without asking for code review.
