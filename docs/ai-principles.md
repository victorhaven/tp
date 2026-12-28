# AI-Driven Development & Documentation Principles

## 1. Core Principle

AI executes the end-to-end engineering of `tp` autonomously so the human director can direct features and inspect final outcomes in the Unity Editor without performing manual code review.

* **Recommendation & Decision Priority**: Prioritize **1st: Official Standard Guidelines** (e.g., official Microsoft C#/.NET and Unity 6 standards) and **2nd: General Industry Best Practices** over legacy drafts or ad-hoc conventions.
* **No Existing-Code Bias**: Evaluate design choices and audits against official standards and industry best practices rather than rationalizing incidental patterns in existing code.
* **No Fabricated Rules**: Cite a restriction as a project rule only after verifying its explicit presence in `docs/**`.

---

## 2. AI Efficiency & Minimal Rules

* Structure every document for low-token, deterministic AI parsing using tables, explicit lists, and clear schemas rather than verbose prose.
* **Atomic Bullets & Table Cells**: Keep each list item and table cell focused on a single concern without chaining unrelated clauses or `<br>` sub-lists.
* **Single Source of Truth**: Define each rule, constraint, or verification criterion in one authoritative document and link to it from related documents instead of repeating details.
* **Guidelines & Specs Only**: Document only working guidelines, architectural boundaries, feature specifications, authoring schemas, and verification criteria; omit code mirroring, line-by-line call flows, or class/field inventories readable from source code. In `docs/specs/**`, record behavioral contracts, UX intent, settled decisions (`Why`), and deferred scope—omit pixel dimensions, HEX color values, sprite/asset inventories, import settings, and internal event-handling mechanics readable from UXML/USS/C# or enforced by global hygiene tests.
* **Current State vs. Adopted Principles**: Document only what currently exists in the repository; mark confirmed long-term principles for not-yet-introduced systems explicitly as **Adopted Principles (Apply Upon Introduction)** and replace that label with active paths and commands once introduced.
* **Tool-Agnostic Project Documentation**: Keep `docs/**` free of agent-runtime execution mechanics (such as subagent orchestration); place agent runbooks and tool configs under `.agents/`.

---

## 3. Living Documentation & Synchronization Rules

* **Conversation Decisions**: Whenever real-time discussion settles a decision (gameplay rules, screen layout, controls, edge cases, UX preferences, excluded scope, rejected alternatives with rationale, or project rules), immediately synthesize it into the authoritative living specification (`docs/specs/<topic>.md`) or guideline (`docs/*.md`), omitting unconfirmed brainstorming.
* **Work-Time Synchronization**: Whenever implementation or refactoring changes existing behavior, constraints, or introduces an adopted system, update the affected documents within the same task unit without waiting for a separate request.
* **Correction Promotion (Non-Repetition)**: Whenever a user correction exposes a recurring mistake or constraint, persist it within the same task unit—preferring (1) a zero-token automated check (`scripts/` or EditMode tests) and (2) a concise rule in the authoritative `docs/*.md`—and replace any newly introduced system's **Adopted Principles (Apply Upon Introduction)** label with active paths.
* **In-Place Current Truth**: Overwrite superseded rules or specifications in place rather than appending contradictory history so AI never confuses outdated decisions with current truth.
* **Decision Rationale & Rejected Alternatives**: Preserve concise rationale and rejected or deferred alternatives in the relevant spec or guideline so future sessions do not re-propose discarded options.
* **Deprecation Cleanup**: Remove obsolete rules, deleted-feature specs, and their [README.md](../README.md) index entries together to prevent stale documentation; remove stale `docs/ko/**` mirrors during explicit Korean translation sync.
* **Korean Copy & Proper Noun Preservation**: Write living specifications in concise English for read-heavy token efficiency, quoting exact player-facing Korean wording or proper nouns inline (e.g., `(Korean: "...")`) when fixed.
* **Brief Sync Notification**: After recording settled conversation decisions into documentation, report the updated file paths and key settled points in 1–2 concise lines.

---

## 4. On-Demand Korean Translation for Human Inspection

* English primary docs (`AGENTS.md`, `README.md`, `docs/**`) are the **sole authoritative living documents** updated during normal work.
* **No Automatic Sync**: Do **not** automatically create, update, or delete files under `docs/ko/` during normal implementation or documentation tasks.
* **Explicit Sync Only**: Update `docs/ko/` as a 1:1 mirror of the English primary documents (and verify with `python3 scripts/verify-hygiene.py --check-ko-parity`) **only when explicitly requested by the human director**.
* **Path Mapping Rule**:
  * `AGENTS.md` ↔ `docs/ko/AGENTS.md`
  * `README.md` ↔ `docs/ko/README.md`
  * `docs/<subpath>.md` ↔ `docs/ko/<subpath>.md` (including `docs/specs/<topic>.md` ↔ `docs/ko/specs/<topic>.md`)
* **Read Restriction**: AI agents must read only English primary documentation and never read `docs/ko/**` for context gathering.
