# AGENT.md

This file defines baseline working guidance for humans and AI agents collaborating in this repository.

## Purpose

- Keep changes focused, reviewable, and production-safe.
- Prefer existing project patterns over introducing new abstractions.
- Ship complete slices: implementation, validation, and documentation updates when needed.

## Working Principles

- Understand context before editing: read related code paths first.
- Make the smallest change that fully solves the requested problem.
- Avoid unrelated refactors unless they are required to complete the task safely.
- Preserve backward compatibility unless a breaking change is explicitly requested.

## Implementation Guidelines

- Follow current naming, structure, and style in the codebase.
- Keep functions and modules cohesive; extract helpers only when duplication or complexity justifies it.
- Add comments only where intent is non-obvious.
- Prefer deterministic behavior and explicit error handling.

## Testing and Validation

- Run relevant tests for the affected area.
- Add or update tests when behavior changes.
- For bug fixes, include coverage that would have caught the issue.
- If full validation is not possible locally, document what was not run and why.

## Git and Change Hygiene

- Keep commits scoped to one logical change.
- Write clear commit messages with intent and impact.
- Do not revert unrelated local changes.
- Avoid destructive git operations unless explicitly requested.

## Documentation

- Update docs when APIs, configuration, or workflows change.
- Include migration notes for breaking or operationally sensitive changes.

## PR / Handoff Checklist

- Problem addressed and scope clear.
- Code follows existing repository conventions.
- Tests added/updated and relevant checks pass.
- Risks, assumptions, and follow-ups documented.

## Escalation

Escalate early when:

- Requirements are ambiguous or conflicting.
- A change impacts security, data integrity, or public interfaces.
- A task depends on unavailable infrastructure or secrets.
