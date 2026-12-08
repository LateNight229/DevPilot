# PROJECT OS v1.1 Integration Reference Pack

Design-only extension to v1.0 integration. All examples are synthetic. No credentials or executable approval objects. Schema validation is not authorization. No real provider payload schemas are included; generate/pin from installed provider in S0 technical spike.

- `INTEGRATION_EXTENSION.md`: integration design, official sources, runtime gates, 60 application integration test cases (NOT_RUN).
- `schemas/`: 8 AW Draft 2020-12 JSON schemas.
- `examples/`: 8 valid synthetic AW examples.
- `legacy/`: byte-identical copies of 3 original v1.0 schemas and examples (task-context, agent-report, ai-proposal). Full original pack remains separate.
- `validate_integration.py`: offline reference validator; `VALIDATION.json` contains executed results.
- `LEGACY_SHA256.json`: original copied byte hashes; `SOURCE_SHA256.json`: design source inventory.

Run locally in Python 3.11+ with `python -m pip install jsonschema` (prefer isolated venv), then `python validate_integration.py`. No network/provider calls in script. It tests structural examples and negative mutations plus selected semantic checks; production must implement JCS, source identity and current authority, OS isolation and provider verification. The `aw-approval-preview` is a preview, never a grant. Do not import internal observations or Verified capability flags as truth. Reference pack is draft, not a runnable orchestration service.
