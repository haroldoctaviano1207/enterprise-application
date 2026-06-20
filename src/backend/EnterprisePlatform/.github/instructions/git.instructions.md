Git and branching guidance

Branching model
- Use feature branches off main. Name branches: feature/<description>, fix/<ticket>, hotfix/<issue>.
- Protect main with required reviews and CI checks.

Commits
- Use Conventional Commits: feat:, fix:, chore:, docs:, refactor:, test:.
- Keep first line short (≤72 chars) and include a body when necessary.

Pull requests
- PR description must include: purpose, related tickets, testing instructions, and migration steps if any.
- Assign reviewers and link to the relevant architecture note when touching domain models or events.

Code reviews
- Review for architecture compliance (bounded contexts, aggregate boundaries), tests, and security.
