---
name: verify-convergence
description: >-
  Run the independent verification and convergence loop before reporting
  completion of any task that creates, modifies, or refactors production C#
  code, scenes, UI Toolkit assets, or player-facing features in tp.
---

# Verification Convergence Runbook

Use this procedure to ensure all mechanical checks and cold-read quality criteria in [docs/verification.md](../../../docs/verification.md) converge to `0` unresolved violations before handing results to the director.

## Exemption

Skip the independent review subagent for trivial non-code edits (such as single-line documentation typo fixes); still run applicable documentation and `docs/ko/**` sync checks in [docs/ai-principles.md](../../../docs/ai-principles.md).

## Steps

1. **Run Mechanical & Runtime Checks First (Main Agent)**
   * Execute Steps 1–4 and Step 7 of [docs/verification.md](../../../docs/verification.md) (strict compilation, EditMode/PlayMode tests, PlayMode execution with Mobile Portrait `9:16` Game View capture and Console 0-error check, external data validators, and working-tree/asset hygiene).
   * Fix every mechanical or runtime failure before launching independent review.

2. **Invoke Fresh Read-Only Review Subagent (Cold-Read Audit)**
   * Launch a fresh `research` subagent with no prior implementation conversation context.
   * Provide the subagent with:
     * The current `git status` and full `git diff` (plus paths of newly created and sibling files).
     * Paths to [docs/verification.md](../../../docs/verification.md), [docs/architecture.md](../../../docs/architecture.md), [docs/implementation.md](../../../docs/implementation.md), [docs/ai-principles.md](../../../docs/ai-principles.md), and every active `docs/specs/*.md` relevant to the task.
   * Instruct the subagent to evaluate strictly as a cold-read third party against:
     * All 7 Self-Documentation, Naming & Code Quality Pass/Fail criteria in [docs/verification.md](../../../docs/verification.md).
     * Active living specifications and project guidelines.
     * Documentation, [README.md](../../../README.md) index, and 1:1 `docs/ko/**` translation parity.
   * Require the subagent to return either **`PASS (0 issues)`** or a numbered list of concrete, file-and-symbol-cited violations.

3. **Iterate Until Converged (Max 3 Rounds)**
   * If the review subagent returns **`PASS (0 issues)`**, proceed to Step 4.
   * If `1` or more violations are reported:
     1. Fix every reported violation in the main agent (including exhaustive sibling fixes).
     2. Re-run all affected mechanical and runtime checks from Step 1.
     3. Launch a new fresh `research` subagent for the next audit round.
   * **Escalation Cap (3 Rounds)**: If unresolved conflicts or ambiguous specifications still remain after **3** review rounds, stop iterating and escalate only the concrete unresolved trade-offs or spec questions to the director.

4. **Concise Director Handover**
   * Report completion concisely in three short blocks without asking the director to review code:
     1. **Observable Changes & Editor Check Points**: What changed on screen, controls, and results, plus exact steps to check in the Unity Editor.
     2. **Mechanical Verification**: Strict compile, test suites, runtime/Game View, and Console status.
     3. **Independent Audit Convergence**: Number of audit rounds executed and final `0`-issue pass status (plus any updated `docs/**` / `docs/ko/**` paths).
