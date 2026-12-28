# Commit Message Convention

## 1. Core Rule

Because the Git maintainer manages the repository history in Korean, **all Git commit message subjects and bodies must be written in Korean**, prefixed by a standard lowercase Conventional Commits type tag.

---

## 2. Commit Message Format

```text
<type>: <Korean summary in noun-ending or concise phrase>

- <Korean bullet summarizing a key change or rationale 1>
- <Korean bullet summarizing a key change or rationale 2>
```

### 2.1 Formatting Rules

* **Subject Line**:
  * Follow the `<type>: <Korean summary>` format using a concise Korean noun phrase (e.g., `초기 문서 체계 구축`).
  * Aim for 50 characters or fewer, with a hard limit of 72 characters.
  * Do not end the subject line with a period (`.`).
* **Body (Optional)**:
  * Leave one blank line between the subject line and the body.
  * Omit the body for simple, single-purpose changes.
  * Record multiple changes or rationale as a Korean bulleted list (`- `) wrapped at 72 characters or fewer per line.
  * Summarize functional changes and rationale rather than mirroring the diff.
  * Cite only essential short identifiers (core symbol, scene, asset, or document names), omitting directory paths and `.meta` files.
  * Record only actual changes introduced in the commit (additions, modifications, or deletions), omitting unchanged items.

---

## 3. Allowed `<type>` Tags

| Type | Description |
| :--- | :--- |
| `feat` | Addition of a new feature or game system |
| `fix` | Bug fix |
| `docs` | Documentation creation, modification, or deletion |
| `refactor` | Code refactoring without changing external behavior |
| `style` | Code formatting, naming, or lint fixes without logic changes |
| `test` | Addition or modification of tests |
| `perf` | Performance optimization |
| `build` | Build system, Unity project settings, or external package changes |
| `ci` | CI/CD pipeline or automation script changes |
| `chore` | Miscellaneous maintenance tasks not modifying source or test files |
