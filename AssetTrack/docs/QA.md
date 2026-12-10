# QA and submission checklist
- [ ] Build and run automated tests; record actual results.
- [ ] Sign in with correct and incorrect credentials; sign out; verify no registration page.
- [ ] Create User account; verify read-only access and direct access to /users denied.
- [ ] Create, edit, inspect and delete a device without history; reject duplicate tag and invalid dates.
- [ ] Create, edit, deactivate and delete an employee without history.
- [ ] Assign available device; reject duplicate assignment; return and verify Available status and history.
- [ ] Verify deletion blocked for records with history; test search, filters and pagination.
- [ ] Test keyboard navigation, visible focus, labels, narrow viewport and error feedback.
- [ ] Run Chrome Lighthouse accessibility and performance audits on deployed pages; record scores. Run axe DevTools, fix reported issues and retest. Validate rendered HTML and CSS using W3C validators without sending private data. No compliance claim until verified.
- [ ] Verify Render restart preserves data and production errors do not expose stack traces.
- [ ] Trello: Backlog, In Progress, Testing, Done; cards for setup, database, auth, CRUD, assignments, search, QA, docs, deployment and video. Add acceptance checklists and due dates; move cards only after verification.
- [ ] Rubric: demonstrate working features (30), responsive and accessible UX (20), error handling (15), README/comments/Trello (15), video (20).
- [ ] Submit actual Trello, GitHub, deployed site and YouTube links.

## Optional features
- Open a device, scan its QR with a local scanner and compare the decoded asset tag; print preview should hide navigation.
- As Admin create a device expiring in 10 days, run Notifications, preview its email, then run again: no duplicate should appear. Restart and repeat.
- Verify retired, expired and out-of-window devices are excluded. Verify a regular User cannot open /notifications.
- Verify DATA_DIR/outbox contains .eml files and survives Render restart. No email should actually be delivered.
