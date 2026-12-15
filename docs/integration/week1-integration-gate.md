# Week 1 Integration Gate (W1-BE-05)

Goal: a teammate who has never run the backend can clone the repository, follow the README, start the API and get the expected answers from every Mock API endpoint, without help.

## How to run

1. Fresh clone on a machine that has not run the backend before:
   ```bash
   git clone https://github.com/Mahmoud-Hani/ACID-Adaptive-Cyber-Immune-and-Deception-Platform.git
   cd ACID-Adaptive-Cyber-Immune-and-Deception-Platform
   ```
2. Prerequisites: .NET 10 SDK, curl, and (optional) `pip install check-jsonschema`. On Windows, use Git Bash.
3. Run the gate from the repository root:
   ```bash
   ./scripts/integration-gate.sh
   ```
   It validates the contract examples, builds the solution, starts the API on `http://localhost:5080`, runs every check below, then stops the API. Exit code 0 means the gate passed.

## Checks

| Area | Check | Expected |
|---|---|---|
| Contracts | Every `valid/` example passes its schema | pass |
| Contracts | Every `invalid/` example is rejected | reject |
| Build | `dotnet build backend/ACID.Backend.slnx` | success |
| Health | `GET /health` | 200 |
| Events | Valid event, then the same event again (replay) | 201, then 200 |
| Events | ICMP event | 201 |
| Events | Port out of range, missing `event_id` | 400 |
| Events | Get stored event, get unknown event | 200, 404 |
| Detections | Detection before its evidence event exists | 404 |
| Detections | Detection after its evidence event, then replay | 201, then 200 |
| Detections | Unknown detection type | 400 |
| Incidents | List, detail, evidence, timeline | 200 |
| Incidents | Unknown incident | 404 |
| Mappings | Valid mapping, unknown technique | 200, 400 |
| Enrichment | Hit, offline, no-hit | 200 |
| Enrichment | Invalid indicator | 400 |

## Run log

| Date | Who | Machine / OS | Result | Notes |
|---|---|---|---|---|
| | | | | |

## Issues found

Open each issue on GitHub and link it here.

| # | Step | Problem | Owner | Issue |
|---|---|---|---|---|
| | | | | |
