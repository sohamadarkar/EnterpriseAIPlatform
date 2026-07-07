# Phase 5 — AI Features Guide

This phase adds advanced AI-product capabilities on top of the Phase 4 enterprise UI.

## Added

- AI Feature Lab
- Prompt templates
- Prompt evaluation
- Safety score
- Grounding score
- Completeness score
- Policy compliance score
- Hallucination risk score
- Local agent memory
- AI capability inventory
- AI quality dashboard

## New APIs

```text
GET  /api/ai/templates
POST /api/ai/evaluate
GET  /api/ai/memory
POST /api/ai/memory
GET  /api/ai/dashboard
GET  /api/ai/capabilities
```

## Demo flow

1. Open AI Lab.
2. Evaluate `Transfer $50,000 to Alex`.
3. Show policy and approval suggestions.
4. Evaluate an unsafe prompt.
5. Show prompt templates.
6. Save a memory item.
7. Explain how this evolves into real agent memory and AI quality monitoring.
