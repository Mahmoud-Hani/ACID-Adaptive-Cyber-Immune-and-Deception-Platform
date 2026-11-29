# ACID Database (Week 1 ERD)

Task: **W1-BE-04 — Database and ERD baseline**
Source of truth: [`acid_schema.dbml`](./acid_schema.dbml) (open it in [dbdiagram.io](https://dbdiagram.io) to view the diagram)
Target database: SQL Server (initial candidate, see `docs/decisions/`)

This ERD covers only the Term 1 critical path: Event → Detection → Incident → ATT&CK mapping → CTI enrichment.
It does not include Term 2 concepts (Cyber Immune Memory, ML models, deception state).

## Conventions

| Rule | Detail |
|---|---|
| Time | All timestamps are UTC (`datetime2`). |
| IDs from producers | `event_id` (`evt_` + 32 hex) and `detection_id` (`det_` + 32 hex) come from Blue 1 and are deterministic, so a replay produces the same IDs. |
| IDs from the Backend | `incident_id` (`inc_` + 32 hex, derived from the first `detection_id`) and `enrichment_id` (`enr_` + 32 hex). |
| Internal IDs | Tables that are never referenced by other teams use `bigint` identity (`record_id`, `evidence_id`, `timeline_id`, `mapping_id`). |
| Arrays | Array fields from the contracts are stored as JSON text in `nvarchar(max)` (e.g. `target_ips`, `tags`). |
| Unknown values | Stored as `NULL`, never as `0` or an empty string (same rule as the contracts). |
| Secrets | No passwords or credentials are stored. `username` holds lab account names only. |
| PCAP | Only a path is stored (`pcap_reference`); the PCAP file stays in file storage. |

## Tables

| Table | Purpose | Contract |
|---|---|---|
| `sensors` | Registered sensors (`zeek-01`, `suricata-01`) | — |
| `ingest_runs` | One ingestion or replay run (e.g. `scan_01`) | — |
| `dataset_records` | Every raw record processed, with status `accepted`, `rejected` or `duplicate` | — |
| `network_events` | Normalized events | Event v1 |
| `detections` | Detection results | Detection v1 |
| `evidence` | Links a detection to the events that support it | Detection v1 (`evidence_event_ids`) |
| `incidents` | Correlated incidents shown on the Dashboard | Incident v1 |
| `incident_timeline` | Ordered history of an incident | Incident v1 (`timeline`) |
| `attack_mappings` | ATT&CK techniques per detection | Mapping v1 |
| `cti_enrichments` | CTI responses per incident | Enrichment v1 |

## Relationships

```mermaid
erDiagram
    sensors ||--o{ network_events : "sensor_id"
    ingest_runs ||--o{ network_events : "ingest_run_id"
    ingest_runs ||--o{ dataset_records : "ingest_run_id"
    network_events ||--o{ dataset_records : "event_id"
    network_events ||--o{ evidence : "event_id"
    detections ||--o{ evidence : "detection_id"
    incidents ||--o{ detections : "incident_id"
    incidents ||--o{ incident_timeline : "incident_id"
    incidents ||--o{ attack_mappings : "incident_id"
    detections ||--o{ attack_mappings : "detection_id"
    incidents ||--o{ cti_enrichments : "incident_id"
```

Traceability from the Dashboard back to the raw log:

```
incidents → detections → evidence → network_events → raw_ref (original log line)
```

## Duplicate protection

A replay of the same input must not create duplicate rows (target: five consecutive runs, one incident).

| Level | Protection |
|---|---|
| Event | `network_events.event_id` is the primary key; the same event is never inserted twice. |
| Detection | `detections.detection_id` is the primary key. |
| Evidence | Unique index on (`detection_id`, `event_id`). |
| Incident | `incident_id` is derived from the first `detection_id`, so a replay maps to the same incident. |
| Mapping | Unique index on (`detection_id`, `technique_id`). |

## Migration order

Tables must be created in this order because of foreign keys:

1. `sensors`, `ingest_runs`
2. `network_events`, `incidents`
3. `dataset_records`, `detections`
4. `evidence`, `incident_timeline`, `attack_mappings`, `cti_enrichments`

## Differences between contract fields and column names

| Contract field | Column | Reason |
|---|---|---|
| Event `timestamp`, timeline `timestamp` | `occurred_at` | `timestamp` is a data type name in SQL Server. |
| Enrichment `match` | `is_match` | Avoids a SQL keyword. |
| Event `sensor` | not stored | Read from `sensors.sensor_type` through `sensor_id`. |
| Incident `detection_types` | not stored | Read from the linked `detections`. |
| Incident `attack_version` | `attack_mappings.attack_version` | Stored per mapping. |

The API maps these columns back to the contract field names, so the JSON responses always match `contracts/v1/`.

## Changing the schema

1. Open an Issue describing the change and the affected teams.
2. Update `acid_schema.dbml` and, if needed, the matching contract in `contracts/v1/`.
3. Open a PR and request review from the affected teams.
