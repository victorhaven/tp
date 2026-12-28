# Game Data Principles

> **Status**: **Adopted Principles (Apply Upon Introduction)**. External `GameData` tables and static validation scripts are not yet present in `VictorHaven.TP.Client`; update this document with active file paths and script commands once introduced.

## 1. External Data Authoring

* **External Live-Service Tables**: Store balance, monster, enhancement, and progression definitions in external data tables (such as RFC 4180 CSV or schema-validated JSON) rather than hardcoding live-tunable values in code or Unity assets, enabling remote balance patches and future server sharing.
* **File Encoding & Formatting**: Encode text tables as UTF-8 without BOM using LF (`\n`) line endings only, with unique `lower_snake_case` headers and identifiers and no stray leading or trailing whitespace.
* **Presentation Separation**: Keep domain tables strictly free of UI sorting or layout policies ([implementation.md](./implementation.md)).

---

## 2. Automated Static & Semantic Validation

* **Mandatory Validation Script**: Maintain an automated validation script executed whenever external game data changes and required to exit with code `0` ([verification.md](./verification.md)).
* **Format & Integrity Checks**: Validate encoding, line endings, schema columns, primary-key uniqueness, **cross-table referential integrity** (every foreign ID resolves), and **domain value invariants** (such as probability ranges/sums, non-negative costs, and color hex formats).
* **No Redundant Hash-Collision Check**: Do not enforce 32-bit hash-collision rejection checks, as `Id` equality verifies exact string values ([implementation.md](./implementation.md)).
