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
     * EditMode & PlayMode tests (including `AssetHygieneTests` vendor-isolation checks)
     * Repository hygiene gate (`python3 scripts/verify-hygiene.py`)
     * External data validators (when `GameData` changed)
     * Runtime PlayMode + Mobile Portrait `9:16` Game View capture + Console `0`-error check (when runtime UI, scenes, or gameplay changed)
   * Fix every mechanical or runtime failure before invoking any audit subagent.

2. **Select the Right-Sized Audit Tier**
   * **Tier 0 (Exempt — Skip Subagent)**: Documentation typo fixes, Inspector/project setting-only tweaks, or single-asset/atlas additions with no new production C# behavior. Proceed directly to Step 4 after Step 1 passes.
   * **Tier 1 (Lightweight Audit — `Model: "flash"`)**: Small refactors, single-view UI/USS changes, or test/script updates (`<= 4` changed code/UI/script files, no new `Core` domain logic or spec/architecture changes). Pass only `git diff`, changed files, and directly relevant primary docs (omit unrelated docs and sibling files).
   * **Tier 2 (Full Cold-Read Audit — `Model: "inherit"`)**: New player-facing features or screens, `Core` domain logic, architecture/spec changes, or pre-commit milestone audits. Pass `git diff`, changed/new files, directly related sibling files, and only the primary docs relevant to the modified areas.
   * **Semantic Focus Only**: Do **not** ask the audit subagent to re-check items already enforced by Step 1 (`verify-hygiene.py`, `--strict` compiler, `AssetHygieneTests`). Instruct it to focus strictly on:
     * Naming-to-behavior alignment and cold-read clarity
     * Responsibility boundaries, SOLID/DRY, and speculative code
     * Active living specification compliance
     * Meaning-level `docs/ko/**` translation fidelity (only when documentation changed)
   * Require either **`PASS (0 issues)`** or a numbered list of concrete, file-and-symbol-cited violations.

3. **Iterate With Delta Re-Audits (Max 3 Rounds)**
   * If Round 1 returns **`PASS (0 issues)`**, proceed to Step 4.
   * If `1` or more violations are reported:
     1. Fix every reported violation (including equivalent sibling occurrences).
     2. Re-run all affected Step 1 gates.
     3. For **Round 2+**, launch a fresh **delta-only** `research` subagent using **`Model: "flash"`** (unless Tier 2 structural/architectural edits were made) with **only** the prior violation list and the diff/files touched to fix them (never re-reading already-clean files or unrelated docs). Purely mechanical 1–3 line fixes already proven by `--strict`, tests, and `verify-hygiene.py` do not require re-reading unrelated files.
   * **Escalation Cap (3 Rounds)**: If unresolved conflicts or ambiguous specifications remain after **3** rounds, stop iterating and escalate only the concrete unresolved trade-offs or spec questions to the director.

4. **Concise Director Handover**
   * **Pre-Handover Non-Repetition Check**: Before finalizing, verify that any newly introduced system's `Apply Upon Introduction` status label in `docs/**` is updated and that recurring session corrections are promoted to a zero-token gate or `docs/*.md` (+ `docs/ko/**`); if agent-workflow rules/skills under `.agents/` should also change, proactively propose the update (or suggest `/learn`) in the handover.
   * Report completion concisely in three short blocks without asking the director to review code:
     1. **Observable Changes & Editor Check Points**: What changed on screen, controls, and results, plus exact steps to check in the Unity Editor.
     2. **Deterministic Verification**: Strict compile, test suites, `scripts/verify-hygiene.py`, runtime/Game View, and Console status.
     3. **Audit Tier & Convergence**: Executed tier (Tier 0 / Tier 1 / Tier 2), round count, final `0`-issue status, and any updated `docs/**` / `docs/ko/**` paths.
