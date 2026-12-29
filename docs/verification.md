# Verification & Quality Criteria

## 1. Automated Testing Scope

| Target | Test Mode | Rule |
| :--- | :--- | :--- |
| **`Core` Domain Behavior (`Model`, `Presenter`)** | EditMode TDD (`Core.Tests`) | Write behavior-driven tests first for stateful transitions, enhancement/progression calculations, and use-case flows; wire real `Model`s with minimal View doubles and consolidate variations with `[TestCase]`. |
| **`Core` Simple Data (DTOs, Constants)** | Excluded | Omit tests for pure data structures without domain logic or branching. |
| **`UnityWorld` Engine Adapters & Assets** | EditMode (`UnityWorld.Tests`) | Verify deterministic adapters (save migration/atomic writes, data loading) and **global reusable asset hygiene invariants** (`AssetHygieneTests`), cleaning up temporary Unity objects (`DestroyImmediate`) and files in `[TearDown]`. Omit per-screen asset, UXML, pixel-dimension, sprite-name, or import-setting mirroring tests. |
| **Consumer Flows (Screen, Controls, Audio)** | PlayMode (`UnityWorld.PlayModeTests`) | Keep concise smoke tests verifying real runtime UI Toolkit visibility, primary user interactions, SFX/BGM triggers, modal/teardown flows, and zero Console errors. Omit hardcoded pixel dimensions, sprite filenames, scene object child counts, and exhaustive low-level pointer-event permutations. |
| **Visual-Only UI & Layout Assets (No C# Behavior)** | Excluded | Omit per-screen C# tests for visual-only UXML/USS or layout tasks without runtime C# behavior; verify via existing global hygiene gates, Mobile Portrait `9:16` Game View / UI Builder inspection, and zero Console errors. |

---

## 2. Self-Documentation, Naming & Code Quality Pass/Fail Criteria

Every code change must pass all 7 criteria with `0` violations from the perspective of a cold-read third party who has no prior implementation context:

| # | Criterion | Pass Condition |
| :--- | :--- | :--- |
| **1** | **Cold-Read Self-Documentation** | A reader with no prior context can understand every type, method, parameter, and field from signatures and implementation alone without comments. |
| **2** | **Name-to-Behavior Alignment** | No misleading verbs or hidden side effects (e.g., query methods mutating state, or initializers silently creating/persisting unrelated entities). |
| **3** | **Vocabulary Consistency & File Match** | One consistent domain term per concept with no uncontextualized abbreviations, and every top-level type name matches its file name 1:1. |
| **4** | **SOLID, DRY & Zero Speculative Code** | Single responsibility per type/method, zero duplicated lookup/conversion/validation logic already present elsewhere, zero dead code, and zero single-implementation `UnityWorld` interfaces. |
| **5** | **Explicit Contracts & Fail-Fast** | Constructor preconditions guarded, required `[SerializeField]` and UXML lookups fail fast without silent `null` guards, and expected failures use `Try*` or result types instead of exceptions. |
| **6** | **Exhaustive Sibling Consistency** | Refactored or fixed patterns are applied consistently across all equivalent occurrences in the codebase with no leftover partial migrations. |
| **7** | **Architecture, Spec & Hygiene Alignment** | Full compliance with [architecture.md](./architecture.md), [implementation.md](./implementation.md), active [docs/specs/**](../README.md), and clean working-tree/asset hygiene. |

* **Blocker vs. Non-Blocking**: All 7 criteria above are enforced as **Blockers**. In particular, self-documenting code violations are non-negotiable Blockers when a name contradicts behavior or hides side effects, uses opaque/generic terms whose responsibility or action cannot be understood without reading the body, or bundles hidden compound responsibilities into one type, method, or boolean flag. Pure synonym preferences on already-clear code, unnecessary micro-splitting, and speculative extra guards are non-blocking and do not trigger convergence re-iterations.

---

## 3. Verification Pipeline & Completion Criteria

Execute all applicable steps in order before considering a task complete:

| Step | Target | Method / Command | Completion Criteria |
| :--- | :--- | :--- | :--- |
| **1. Compilation** | All C# assemblies | `unity recompile --project-path VictorHaven.TP.Client --strict --format json` | `success: true`, `0` errors, `0` warnings (`.editorconfig` enforced) |
| **2. Automated Tests** | EditMode & PlayMode suites | Full `EditMode` (`unity test VictorHaven.TP.Client --mode EditMode --format json -o /tmp/tp-editmode.xml`, or `unity cmd test run --mode editor` when the Editor is open); for `PlayMode`, use targeted `--filter` on affected fixtures/tests during inner-loop iterations, audit fixes, and localized single-feature changes, and run the full `PlayMode` suite (`--mode PlayMode -o /tmp/tp-playmode.xml`, or `unity cmd test run --mode playmode --async-tests true`) once as the final post-audit gate for shared-infrastructure changes (`Starter`, `Bootstrapper`, `SceneTransitioner`, `WindowStack`, `UiSfxHandler`, `Localization`, persistence) or before commits/milestones | `success: true`, `0` failing tests (no stray report files in repo) |
| **3. Runtime & Visual Check** | Modified scenes, UI, and gameplay | Verify Console `0` errors/warnings and runtime state assertions (`ActiveScene`, camera/cover/listener state); capture a Mobile Portrait (`9:16`) Game View screenshot only when visual UI, layout (UXML/USS), fonts, sprites, shaders, or camera presentation changed (omit screenshot capture for logic/wiring-only changes or empty placeholder scenes without UI) | Visible/unclipped layout when visually changed, expected controls and results, `0` Console errors or warnings |
| **4. External Data Validation** | Modified `GameData` tables | Run active static validation script ([game-data.md](./game-data.md)) | Exit code `0` with `0` format, reference, or invariant errors |
| **5. Code Quality & Self-Doc Audit** | Modified code/UI/doc/script files (and affected siblings) | Audit code/doc-only diff (`git diff -- '*.cs' '*.uxml' '*.uss' '*.md' '*.py'`) against Section 2 Blocker criteria; inspect sibling files selectively when cross-file contracts are affected | `0` unresolved Blocker violations across all 7 criteria |
| **6. Doc Sync** | `AGENTS.md`, `README.md`, `docs/**` | Inspect against [ai-principles.md](./ai-principles.md) | All conversation and work-time changes reflected in English primary docs and `README.md` index (`docs/ko/**` updated only when explicitly requested) |
| **7. Working Tree & Asset Hygiene** | `git status`, `git diff`, `.meta`/GUID, vendor isolation, forbidden patterns, `README.md` links | Run `python3 scripts/verify-hygiene.py` (add `--check-ko-parity` only when explicitly syncing `docs/ko/**`) and inspect `git status` / `git diff` | Exit code `0` with `0` hygiene, `.meta`/GUID, vendor-isolation, forbidden-pattern, or link errors |

---

## 4. Convergence & Handover Requirement

* **Iterate Until Zero Violations**: Never report an implementation or refactoring task complete with remaining test failures, Console errors, visual defects, naming/self-documentation gaps, or documentation drift; fix and re-verify until all applicable steps converge to `0` violations.
* **Consumer-Focused Handover**: Report completion concisely with (1) observable screen, control, and result changes plus Unity Editor check points, and (2) a brief verification pass summary, without asking the human director to review code.
