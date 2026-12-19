# Workflow, Change Tracking & Hygiene Rules

## 1. Mandatory Changelog Updates
- Every time a task is completed, record an entry in `.agents/CHANGELOG.md` with date, scope, summary of changes, and affected modules.

## 2. System Feature Registry (Strictly Local — NEVER Push to GitHub)
- Maintain `.agents/SYSTEM_FEATURES.local.md` as the single master catalog of all system features.
- Whenever a task adds or updates a feature, update `.agents/SYSTEM_FEATURES.local.md` using this exact format for each feature:
  - **Chức năng `<Tên chức năng>`**:
    - **Các bảng sử dụng**: `<Table1, Table2, ...>`
    - **Mục đích**: `<Mô tả mục đích nghiệp vụ>`
    - **Vị trí trên Web**: `<Kitsune.Web.User / Kitsune.Web.Admin route & widget>`
    - **Vị trí trên Ứng dụng Mobile**: `<Kitsune.App screen & widget>`
    - **API gọi đến**: `<METHOD /api/...>`
- `.agents/SYSTEM_FEATURES.local.md` MUST stay in `.gitignore` and MUST NEVER be staged, committed, or pushed to GitHub.

## 3. Targeted Verification Only
- Do NOT re-test completed features that were not touched by the current task.
- Example: if Feature A is already complete and the user asks to build Features B and C without modifying Feature A, test only B and C (plus build/typecheck of modified packages).

## 4. Zero Leftover Temporary or Junk Files
- After completing any task, remove all temporary scripts, scratch files, debug dumps, unused assets, and leftover generated artifacts created during the session.
- Always inspect `git status` before concluding a task.
