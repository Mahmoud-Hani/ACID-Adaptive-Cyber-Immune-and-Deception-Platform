# ACID — Requirements & Acceptance Criteria (Term 1 MVP)

**Task:** 02-W1-B2 — Requirements & Acceptance Matrix  
**Scope:** Term 1 MVP only  
**Source of truth:** `README.md`, `contracts/v1/*.schema.json`, and `docs/database/README.md` / `docs/database/acid_schema.dbml`.

## 1. Purpose and scope

ACID Term 1 MVP provides a defensive pipeline in an isolated VirtualBox lab. It supports two scenarios:
- Port scanning — MITRE ATT&CK `T1046`.
- SSH brute force — MITRE ATT&CK `T1110.001`.

The pipeline is: Red Team traffic simulation → Zeek/Suricata telemetry → Blue Team parsing, normalization and detection → Backend ingestion, correlation and risk scoring → AI-team ATT&CK mapping and CTI enrichment → React dashboard investigation.

Term 2 items (AI/ML anomaly detection, Cowrie deception, Cyber Immune Memory and expanded detection scenarios) are out of scope for this MVP.

## 2. Functional requirements

### FR-01 — Collect network telemetry
**Requirement:** The system shall collect network telemetry from Zeek and Suricata for the authorized lab scenarios, including Zeek `conn.log` and `ssh.log` sources where applicable.  
**Owner:** Blue Team / Lab (sensor and parser integration).  
**Acceptance criteria:**
- Telemetry records from the supported sensor sources can be processed.
- Each normalized record identifies its sensor and sensor instance.
- The original source can be traced using `raw_ref`; `pcap_reference` is retained when available.

### FR-02 — Normalize events to Event v1
**Requirement:** Blue Team parsers shall convert raw sensor records into the unified Event v1 JSON contract.  
**Owner:** Blue Team.  
**Acceptance criteria:**
- Output contains every required Event v1 field: `event_id`, `event_version`, `timestamp`, `event_type`, source/destination IP and port fields, protocol, ICMP fields, service, sensor fields, traffic counters, outcome, username, `raw_ref`, and `pcap_reference`.
- `event_version` is `1.0`; timestamps use UTC with a `Z` suffix.
- Unknown or not-applicable values are represented as `null` where the contract permits it.
- Output validates against `contracts/v1/event.schema.json`; additional properties are rejected.
- Authentication events use `event_type=authentication_attempt`, `service=ssh`, and a non-null `outcome`; network connection events have null `outcome` and `username`.

### FR-03 — Detect Port Scan activity
**Requirement:** The Blue Team detection engine shall identify multiple connection attempts across distinct destination ports within a configured time window.  
**Owner:** Blue Team (detection rule owner: Blue 1, subject to team confirmation).  
**Acceptance criteria:**
- Detection is based on the `unique_destination_ports` metric.
- A detection is emitted only when the configured threshold condition is met within the evaluated window.
- The resulting Detection v1 has `detection_type=port_scan`, `metric=unique_destination_ports`, source IP, destination IP/port sets, window boundaries, observed value, configured threshold, severity, explanation, detector version and supporting event IDs.
- The detection's supporting event IDs resolve to stored Event v1 records.
- The exact numeric threshold and time window must be supplied by Blue 1; they are intentionally not hard-coded in this document.

### FR-04 — Detect SSH brute-force activity
**Requirement:** The Blue Team detection engine shall identify repeated failed SSH authentication attempts within a configured time window.  
**Owner:** Blue Team (detection rule owner: Blue 1, subject to team confirmation).  
**Acceptance criteria:**
- Detection is based on the `failed_auth_attempts` metric.
- Only failed SSH authentication events contribute to the failed-attempt count.
- A detection is emitted only when the configured threshold condition is met within the evaluated window.
- The resulting Detection v1 has `detection_type=ssh_bruteforce`, `metric=failed_auth_attempts`, source IP, destination IP/port sets, window boundaries, observed value, configured threshold, severity, explanation, detector version and supporting event IDs.
- The exact numeric threshold and time window must be supplied by Blue 1; they are intentionally not hard-coded in this document.

### FR-05 — Produce Detection v1 records
**Requirement:** The Blue Team detection engine shall emit detections that conform to `contracts/v1/detection.schema.json`.  
**Owner:** Blue Team.  
**Acceptance criteria:**
- All required Detection v1 fields are present and the object validates against the schema.
- `detection_id` follows the deterministic ID rule in the schema.
- `evidence_event_ids` is non-empty, unique, and references stored Event v1 IDs.
- The detection type and metric pairing follows the schema: port scan → `unique_destination_ports`; SSH brute force → `failed_auth_attempts`.

### FR-06 — Ingest events and detections
**Requirement:** The Backend shall ingest normalized Event v1 records and Detection v1 records through its ASP.NET Core service boundary.  
**Owner:** Backend.  
**Acceptance criteria:**
- Valid contract-conforming records are accepted for persistence.
- Invalid records are rejected with a validation outcome.
- Duplicate Event and Detection IDs do not create duplicate records.
- Exact API route paths, HTTP methods, authentication requirements and response codes are **TBD by Backend**; they are not specified by the inspected MVP README or schemas.

### FR-07 — Correlate detections into incidents
**Requirement:** The Backend shall group one or more detections into Incident v1 records and calculate a risk score for the incident.  
**Owner:** Backend.  
**Acceptance criteria:**
- An incident references one or more detection IDs.
- The incident includes its detection types, source IP, target IPs, first/last seen times, severity, status and analyst-facing explanation.
- The Backend populates evidence and timeline data and maintains links from incident → detections → evidence → network events → original raw log reference.
- Incident output validates against `contracts/v1/incident.schema.json`.
- The precise risk-scoring formula and correlation window are **TBD by Backend** unless separately specified in an approved design.

### FR-08 — Map detections to MITRE ATT&CK
**Requirement:** The AI Team mapping component shall map supported detections to ATT&CK techniques using the evidence and the versioned Mapping v1 contract. The Backend stores the mapping and aggregates supported techniques into `Incident.techniques`.  
**Owner:** AI Team (mapping); Backend (persistence and incident aggregation).  
**Acceptance criteria:**
- Port Scan mappings use `T1046` / `Network Service Discovery` / `TA0007` / `Discovery`.
- SSH brute-force mappings may use `T1110` or `T1110.001` as permitted by Mapping v1; the MVP scenario target is `T1110.001` / `Password Guessing` / `TA0006` / `Credential Access`.
- A mapped result contains at least one technique; an `insufficient_evidence` result contains an empty techniques array.
- Each technique includes confidence, reason, unique evidence event IDs and validation status.
- Mapping records validate against `contracts/v1/mapping.schema.json`; the shared `attack_mapping` definition remains consistent with Incident v1.
- The pinned ATT&CK version is supplied by the mapping implementation/configuration; do not assume a version from this requirements file.

### FR-09 — Enrich incidents with CTI
**Requirement:** The AI/CTI component shall enrich incidents with CTI results, using the MVP's offline fixtures where applicable.  
**Owner:** AI Team.  
**Acceptance criteria:**
- Incident CTI summary follows the Incident v1 `cti` object.
- Supported statuses are `pending`, `hit`, `no_hit`, `offline`, and `stale`.
- A CTI failure does not block or delete the incident.
- Enrichment details are associated with the relevant incident.

### FR-10 — Display incidents for analyst investigation
**Requirement:** The React dashboard shall present data-driven incident information for analyst investigation.  
**Owner:** Dashboard / Red 2 (UI design and dashboard fields, subject to team confirmation).  
**Acceptance criteria:**
- Dashboard can display Incident v1 data, including title, status, severity, explanation, source/target IPs, first/last seen, and detection types.
- Analyst can inspect evidence and the incident timeline.
- Supported ATT&CK techniques and CTI summary are displayed when present.
- Dashboard field labels and final layout are subject to the approved dashboard field list; that list was not present in the inspected contract files.

### FR-11 — Support incident status workflow
**Requirement:** The system shall represent incident status using the Incident v1 status values.  
**Owner:** Backend (state and persistence); Dashboard (presentation).  
**Acceptance criteria:**
- Incident status is one of `new`, `investigating`, `resolved`, or `false_positive`.
- Status changes are reflected in the incident data and can be represented in the timeline using `status_change` entries.

## 3. Non-functional requirements

### NFR-01 — Contract compliance
All Event, Detection, Incident and Mapping payloads shall conform to their corresponding versioned JSON Schema contracts in `contracts/v1/`. Required fields must be present and undeclared additional properties must not be emitted.

### NFR-02 — Idempotent processing
Replaying identical input shall not create duplicate event, detection, evidence, incident or mapping records. The database baseline defines primary/unique-key protections; the documented target is five consecutive runs producing one incident for the same replayed input.

### NFR-03 — Time consistency
All contract timestamps shall be UTC ISO 8601 timestamps with a `Z` suffix. Database timestamps shall use UTC `datetime2` values.

### NFR-04 — Data minimization and secret handling
Passwords and credentials shall never be stored. The Event v1 `username` field is for lab account names only. PCAP files remain in file storage; the database stores only their reference path.

### NFR-05 — Traceability
An analyst-visible incident shall be traceable through detections and evidence to normalized network events and the original sensor log line using `raw_ref`.

### NFR-06 — Controlled test environment
Attack simulation and traffic generation shall be performed only in the isolated, authorized VirtualBox lab environment. No public or unauthorized targets are in scope.

### NFR-07 — Resilience to CTI failure
A CTI provider or enrichment failure shall not prevent incident creation, persistence or availability to the dashboard.

### NFR-08 — Maintainable versioned contracts
The system shall use versioned JSON contracts and keep the shared ATT&CK mapping structure consistent between Mapping v1 and Incident v1.

### NFR-09 — Performance and availability targets
Numerical latency, throughput, availability and resource-consumption targets are not defined in the inspected Term 1 MVP documentation. These values require explicit agreement and must not be treated as acceptance thresholds until approved.

## 4. Open decisions / confirmation required

| Item | Current status | Required confirmation |
|---|---|---|
| Port Scan threshold and time window | TBD | Blue 1 detection design |
| SSH failed-login threshold and time window | TBD | Blue 1 detection design |
| Severity assignment rules | Enum defined; rule not specified | Blue 1 / Backend |
| Exact API endpoints and HTTP methods | Not specified in inspected contracts/README | Backend API specification |
| Risk-scoring formula and correlation window | Not specified in inspected contracts/README | Backend |
| Final dashboard field list and filters | Incident contract provides data fields; UI field list not supplied | Red 2 |
| Pinned ATT&CK version | Must be configured; no fixed value asserted here | AI Team |
| MVP approval | README describes Term 1 MVP; separate supervisor approval not verified | Supervisor |

## 5. Out of scope for Term 1

- ML-based anomaly detection and unknown-threat behavior analysis.
- Cowrie honeypot / deception integration.
- Cyber Immune Memory and historical behavior matching.
- Detection scenarios beyond Port Scan and SSH Brute Force.
- Claims of production-grade performance or availability without approved targets.

## 6. Source files

- `README.md`
- `contracts/v1/event.schema.json`
- `contracts/v1/detection.schema.json`
- `contracts/v1/incident.schema.json`
- `contracts/v1/mapping.schema.json`
- `docs/database/README.md`
- `docs/database/acid_schema.dbml`
