---
name: verify-convergence
description: >-
  Run the deterministic-first verification pipeline and tiered independent
  audit loop before reporting completion of any task that creates, modifies, or
  refactors production C# code, scenes, UI Toolkit assets, docs, or
  player-facing features in tp.
---

# Verification Convergence Runbook

Use this procedure to run zero-token deterministic gates first, apply the right-sized cold-read audit tier, and converge to `0` unresolved violations before handing results to the director.

## Steps

1. **Run Deterministic Mechanical & Runtime Gates First (0 LLM Tokens)**
   * Execute Steps 1–4 and Step 7 of [docs/verification.md](../../../docs/verification.md):
     * Strict compilation (`unity recompile --project-path VictorHaven.TP.Client --strict --format json`)
     * Full `EditMode` tests (including `AssetHygieneTests` vendor-isolation checks) and **targeted affected `PlayMode` tests (`--filter`)** to avoid duplicate full `PlayMode` runs before audit fixes
     * Repository hygiene gate (`python3 scripts/verify-hygiene.py`)
     * External data validators (when `GameData` changed)
     * Runtime PlayMode state assertions + Console `0`-error check (capture Mobile Portrait `9:16` Game View screenshot **only** when visual UI, layout, fonts, sprites, shaders, or camera presentation changed; omit screenshots for logic/wiring-only changes or empty placeholder scenes without UI)
   * Fix every mechanical or runtime failure before invoking any audit subagent.

2. **Select the Right-Sized Audit Tier**
   * **Tier 0 (Exempt — Skip Subagent)**: Documentation typo fixes, Inspector/project setting-only tweaks, or single-asset/atlas additions with no new production C# behavior. Proceed directly to Step 4 after Step 1 passes.
   * **Tier 1 (Default Audit — `Model: "flash"`)**: Routine feature implementations, UI/View/USS changes, small-to-medium `Core` domain logic, refactors, and test/script updates that do not modify core architecture or shared infrastructure.
   * **Tier 2 (High-Risk & Milestone Audit — `Model: "inherit"`)**: Architecture/bootstrap/shared-infrastructure changes (`Starter`, `Bootstrapper`, `SceneTransitioner`, `WindowStack`, `UiSfxHandler`), save persistence/schema migrations, external `GameData` or `Localization` foundations, large production C# changes (`>= 6` modified/new production `.cs` files), pre-commit milestones, or explicitly requested deep audits.
   * **Diff & Sibling Scope**: For both Tier 1 and Tier 2, pass a code/doc-only diff (`git diff -- '*.cs' '*.uxml' '*.uss' '*.md' '*.py'`, excluding Unity `.unity`/`.prefab`/`.asset`/`.meta`/`.spriteatlasv2` YAML noise), changed/new files, and only directly relevant English primary docs. Open sibling files selectively only when the diff raises a concrete cross-file contract or consistency question.
   * **Blocker-Only Semantic Focus (Self-Documenting Code Non-Negotiable)**: Do **not** ask the audit subagent to re-check items already enforced by Step 1 (`verify-hygiene.py`, `--strict` compiler, `AssetHygieneTests`). Instruct it to report **Blockers only** and omit pure synonym preferences on already-clear code, unnecessary micro-splitting, or speculative extra guards:
     * **Self-documenting code & naming (non-negotiable Blocker)**: (a) name-to-behavior contradiction or hidden side effects, (b) opaque/generic names (`Process`, `Handle`, `Manager`, `Helper`, `flag`, `data`, etc.) whose responsibility or action cannot be understood without reading the body, or (c) hidden compound responsibilities bundled into a single type, method, or boolean flag.
     * **Correctness, boundaries & specs**: runtime bugs, event/handle leaks, `Core`↔`UnityWorld` boundary violations, SOLID/DRY/dead/speculative code, fail-fast contract violations, and active `docs/specs/**` behavioral mismatches.
     * Meaning-level `docs/ko/**` translation fidelity (only when `docs/ko/**` translation sync was explicitly requested).
   * Require either **`PASS (0 issues)`** or a numbered list of concrete, file-and-symbol-cited Blocker violations.

3. **Iterate With Delta Re-Audits (Max 3 Rounds)**
   * If Round 1 returns **`PASS (0 issues)`**, run the **full `PlayMode` suite once** if shared infrastructure changed (`Starter`, `Bootstrapper`, `SceneTransitioner`, `WindowStack`, `UiSfxHandler`, `Localization`, persistence) or before a commit/milestone, then proceed to Step 4.
   * If `1` or more Blocker violations are reported:
     1. Fix every reported violation (including equivalent sibling occurrences).
     2. Re-run affected fast Step 1 gates (`--strict` compile, full `EditMode`, targeted affected `PlayMode` `--filter`).
     3. For **Round 2+**, **always** launch a fresh **delta-only** `research` subagent using **`Model: "flash"`** (escalate to `"inherit"` if Tier 2 structural/architectural edits were made) whenever any fix was made—never skip Round 2 on fixes. Pass **only** the prior violation list, the code/doc-only fix diff (`git diff -- '*.cs' '*.uxml' '*.uss' '*.md' '*.py'`), and the files touched to fix them (never re-reading already-clean files or unrelated docs).
     4. Once the audit converges to **`PASS (0 issues)`**, run the **full `PlayMode` suite once** if shared infrastructure changed or before a commit/milestone.
   * **Escalation Cap (3 Rounds)**: If unresolved conflicts or ambiguous specifications remain after **3** rounds, stop iterating and escalate only the concrete unresolved trade-offs or spec questions to the director.

4. **Concise Director Handover**
   * **Pre-Handover Non-Repetition Check**: Before finalizing, verify that any newly introduced system's `Apply Upon Introduction` status label in `docs/**` is updated and that recurring session corrections are promoted to a zero-token gate or `docs/*.md`; if agent-workflow rules/skills under `.agents/` should also change, proactively propose the update (or suggest `/learn`) in the handover.
   * Report completion concisely in three short blocks without asking the director to review code:
     1. **Observable Changes & Editor Check Points**: What changed on screen, controls, and results, plus exact steps to check in the Unity Editor.
     2. **Deterministic Verification**: Strict compile, test suites, `scripts/verify-hygiene.py`, runtime/Game View, and Console status.
     3. **Audit Tier & Convergence**: Executed tier (Tier 0 / Tier 1 / Tier 2), round count, final `0`-issue status, and any updated `docs/**` paths (and `docs/ko/**` only if explicitly synced).
