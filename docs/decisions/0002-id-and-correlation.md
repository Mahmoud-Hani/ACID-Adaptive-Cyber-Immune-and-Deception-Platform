# ADR 0002: Identifier Generation and Incident Correlation

- **Status:** Proposed
- **Date:** 2026-11-28
- **Owner:** Backend
- **Reviewers:** Blue 1 (event and detection IDs), Blue 2 (correlation window), AI 2 (tests)
- **Related:** `contracts/v1/`, `docs/database/acid_schema.dbml`, Event v1 decisions BE-01 to BE-10

## Context

The Term 1 demo replays the same PCAP several times. The Backend Guide requires five consecutive successful runs of the primary scenario, and every run must produce exactly **one incident per attack**, with no duplicate events or detections.

This needs two things:

1. Identifiers that stay the same when the same input is replayed.
2. A rule that decides whether a new detection belongs to an existing incident or starts a new one.

## Decision 1: Identifiers

All IDs use a type prefix followed by 32 lowercase hexadecimal characters, so the type of any ID is visible at a glance.

| ID | Produced by | Rule |
|---|---|---|
| `event_id` | Parser (Blue 1) | `evt_` + first 32 hex chars of SHA-256 over `sensor_id\|timestamp\|source_ip\|source_port\|destination_ip\|destination_port\|protocol\|event_type` |
| `detection_id` | Detection engine (Blue 1) | `det_` + first 32 hex chars of SHA-256 over `detection_type\|source_ip\|window_start\|window_end` |
| `incident_id` | Backend | `inc_` + first 32 hex chars of SHA-256 over `incident\|` + the `detection_id` that created the incident |
| `enrichment_id` | Backend | `enr_` + a random GUID in 32-hex format (`Guid.NewGuid().ToString("N")`) |

**Rules for hashed IDs**

- Fields are joined with `|` in the exact order above.
- `null` values are written as empty strings.
- Timestamps are written as `YYYY-MM-DDTHH:MM:SS.ffffffZ` (UTC, six fractional digits).
- Hex output must be **lowercase** (the contracts only accept `[0-9a-f]`). In C#, `Convert.ToHexString` returns uppercase, so call `ToLowerInvariant()`.

**Reference example**

```
input:  zeek-01|2026-11-20T12:00:01.000000Z|10.10.10.20|51520|10.10.10.30|22|tcp|network_connection
output: evt_9806c5d64226feda725680c1c836d07e
```

Producers can use this example to check their implementation.

**Why `enrichment_id` is random:** each CTI lookup is a new record (a later lookup may return a different result), so it does not need replay detection.

### Alternatives considered

| Option | Rejected because |
|---|---|
| Zeek `uid` as `event_id` | Regenerated on every Zeek run, so a replay would create new events. |
| Suricata `flow_id` as `event_id` | Not guaranteed to be globally unique; intended to link EVE records of one flow. |
| Random ID per event | The Backend could never detect a replayed event. |

## Decision 2: Incident correlation

When a valid detection arrives, the Backend attaches it to an existing incident if **all** of the following are true:

1. Same `source_ip`.
2. At least one target IP in common (`detection.destination_ips` ∩ `incident.target_ips`).
3. The incident is open (`status` is `new` or `investigating`).
4. The detection started within **30 minutes** of the incident's `last_seen`.

If no incident matches, the Backend creates a new one, and its `incident_id` is derived from that detection's `detection_id`.

When a detection is attached, the Backend updates `last_seen`, `target_ips` and `severity` (the highest of all linked detections), and adds a timeline entry.

This makes a port scan followed by an SSH brute force from the same source against the same host one incident (see `contracts/v1/examples/incident/valid/mixed-techniques.json`).

### Alternatives considered

| Option | Rejected because |
|---|---|
| One incident per detection | A multi-step attack would appear as several unrelated incidents. |
| Unique `correlation_key` on `source_ip\|target_ip` | Would block any future incident for the same pair, even weeks later. |

## Duplicate protection summary

| Level | Mechanism |
|---|---|
| Event | `event_id` primary key; a replayed event returns `200` and is not stored again. |
| Detection | `detection_id` primary key; a replayed detection creates no new incident. |
| Evidence | Unique index on (`detection_id`, `event_id`). |
| Incident | Deterministic `incident_id`; correlation rule above. |
| Mapping | Unique index on (`detection_id`, `technique_id`). |

## Consequences

- Replaying `scan_01` five times produces the same event, detection and incident IDs every time, so E2E tests can assert on known IDs.
- Blue 1 must implement the hashing exactly as described; a difference in field order, separator, timestamp format or letter case produces a different ID.
- The correlation window is a configuration value (`Correlation:WindowMinutes`, default 30), so it can be tuned without code changes.

## Open questions

- **Blue 2:** confirm the 30-minute window, and whether open incidents should close automatically after a period of inactivity.
- **Blue 1:** confirm the detection window boundaries used in `detection_id` are stable across replays.
