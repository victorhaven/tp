# Verification & Quality Criteria

## 1. Automated Testing Scope

| Target | Test Mode | Rule |
| :--- | :--- | :--- |
| **`Core` Domain Behavior (`Model`, `Presenter`)** | EditMode TDD (`Core.Tests`) | Write behavior-driven tests first for stateful transitions, enhancement/progression calculations, and use-case flows; wire real `Model`s with minimal View doubles and consolidate variations with `[TestCase]`. |
| **`Core` Simple Data (DTOs, Constants)** | Excluded | Omit tests for pure data structures without domain logic or branching. |
| **`UnityWorld` Engine Adapters & Assets** | EditMode (`UnityWorld.Tests`) | Verify deterministic adapters (save migration/atomic writes, data loading) and repository asset integrity, cleaning up temporary Unity objects (`DestroyImmediate`) and files in `[TearDown]`. |
| **Consumer Flows (Screen, Controls, Audio)** | PlayMode (`UnityWorld.PlayModeTests`) | Verify real runtime UI Toolkit visibility, button/control interactions, SFX/BGM triggers, modal flows, and zero Console errors for player-facing features. |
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

---

## 3. Verification Pipeline & Completion Criteria

Execute all applicable steps in order before considering a task complete:

| Step | Target | Method / Command | Completion Criteria |
| :--- | :--- | :--- | :--- |
| **1. Compilation** | All C# assemblies | `unity recompile VictorHaven.TP.Client --strict --format json` | `success: true`, `0` errors, `0` warnings (`.editorconfig` enforced) |
| **2. Automated Tests** | EditMode & PlayMode suites | `unity test VictorHaven.TP.Client --mode EditMode --format json` and `--mode PlayMode --format json` (when installed) | `success: true`, `0` failing tests |
| **3. Runtime & Visual Check** | Modified scenes, UI, and gameplay | Run PlayMode, inspect Mobile Portrait (`9:16`) Game View capture, exercise controls/audio/edge flows, check Unity Console | Visible/unclipped layout, expected controls and results, `0` Console errors or warnings |
| **4. External Data Validation** | Modified `GameData` tables | Run active static validation script ([game-data.md](./game-data.md)) | Exit code `0` with `0` format, reference, or invariant errors |
| **5. Code Quality & Self-Doc Audit** | Modified C# and sibling files | Audit full `git diff` and related files against Section 2 criteria | `0` unresolved violations across all 7 criteria |
| **6. Doc & Translation Sync** | `AGENTS.md`, `README.md`, `docs/**`, `docs/ko/**` | Inspect against [ai-principles.md](./ai-principles.md) | All conversation and work-time changes reflected, `README.md` index synced, strict 1:1 `docs/ko/**` file and structure parity |
| **7. Working Tree & Asset Hygiene** | `git status`, `git diff`, `.meta`/GUID, vendor isolation, forbidden patterns, `docs/ko/**` parity | Run `python3 scripts/verify-hygiene.py` and inspect `git status` / `git diff` | Exit code `0` with `0` hygiene, `.meta`/GUID, vendor-isolation, forbidden-pattern, or `docs/ko/**` structural parity errors |

---

## 4. Convergence & Handover Requirement

* **Iterate Until Zero Violations**: Never report an implementation or refactoring task complete with remaining test failures, Console errors, visual defects, naming/self-documentation gaps, or documentation drift; fix and re-verify until all applicable steps converge to `0` violations.
* **Consumer-Focused Handover**: Report completion concisely with (1) observable screen, control, and result changes plus Unity Editor check points, and (2) a brief verification pass summary, without asking the human director to review code.
