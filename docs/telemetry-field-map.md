# ACID Telemetry Field Map (Zeek / Suricata → ACID Event v1)

| Property              | Value                                                                                            |
| --------------------- | ------------------------------------------------------------------------------------------------ |
| Task                  | W1-BL-01                                                                                         |
| Owner                 | Blue 1                                                                                           |
| Receivers             | Backend (contract review), AI 2 (mapping tests)                                                  |
| Version               | 0.3 (draft, supersedes 0.2)                                                                      |
| Target contract       | Event v1 (`event_version` = `"1.0"`)                                                             |
| Target path           | `docs/telemetry-field-map.md` (see Open Decision D-12)                                           |
| Cross-checked against | Backend ERD `schema.json` (tables `network_events`, `sensors`, `dataset_records`, `ingest_runs`) |

---

## 0. Status Legend and Scope

**How to read this document**

- **[Confirmed]**: the field was seen in our own Zeek/Suricata output (see `sensor-runbook.md`).
- **[ERD]**: the field, type, or rule is confirmed by the Backend ERD (`schema.json`).
- **[Verify]**: standard field name, but not yet checked against our own output. Run the commands in Section 22 before freezing.
- **[Proposed]**: a Blue Team proposal that adds to or changes Event v1. It needs Backend approval before use. It is never applied silently.
- The ACID column uses Event v1 working names. `schema.json` is the **database ERD**, not the JSON contract. The authoritative JSON source is still `contracts/v1/event.schema.json`. Any mismatch becomes a GitHub Issue, not a silent edit.
- Where the JSON field name differs from the database column name, both are shown (for example JSON `timestamp` = DB `occurred_at`).

**Sources consumed in Term 1 [Proposed]**

| Source          | Log / event type                          | Used for                                                         |
| --------------- | ----------------------------------------- | ---------------------------------------------------------------- |
| Zeek            | `conn.log`                                | `network_connection` events (Port Scan)                          |
| Zeek            | `ssh.log`                                 | `authentication_attempt` events (SSH Brute Force)                |
| Suricata        | `eve.json`, `event_type = flow`           | `network_connection` events (corroboration only, see Section 19) |
| Suricata        | `eve.json`, `event_type = alert`          | Not mapped in v0.3 (TBD)                                         |
| Zeek / Suricata | `dns`, `http`, `ssl`, `files`, other logs | Out of scope for Term 1                                          |

---

## 1. Timestamp

## 1. Timestamp

| Property         | Zeek                                          | Suricata                          | ACID                                                      |
|---               |---                                            |---                                |---                                                        |
| Raw Field        | `ts`                                          | `flow.start`                      |`occurred_at`                                              |
| Data Type        | Number (Unix epoch seconds, fractional)       | String (ISO 8601 with offset)     | UTC datetime (`datetime2` in DB, ISO 8601 string in JSON) |
| Required         | Yes                                           | Yes                               | Yes                                                       |
| Example          | `1795437015.123456`                           | `2026-11-23T12:30:15.123456+0000` | `2026-11-23T12:30:15.123456Z`                             |
| Missing Behavior | Reject                                        | Reject                            | Reject                                                    |
| Evidence         | `raw_ref`                                     | `raw_ref`                         | `raw_ref                                                ` |

**Normalization Rules**
- Convert Zeek epoch seconds to UTC. Parse the value as a decimal, not a binary float, so no rounding drift is introduced. Keep exactly 6 fractional digits (pad with zeros if Zeek wrote fewer).
- Parse the Suricata ISO 8601 timestamp (offset written as `+0000`, no colon) and convert to UTC.
- Canonical output : `YYYY-MM-DDTHH:MM:SS.ffffffZ` (UTC, `Z` suffix, always 6 fractional digits).
- Never replace a missing event timestamp with `created_at` or the processing time.


---

## 2. Connection Identifier

| Property         | Zeek                  | Suricata                    | ACID                              |
| ---------------- | --------------------- | --------------------------- | --------------------------------- |
| Raw Field        | `uid`                 | `flow_id` [Verify]          | No direct field [ERD]             |
| Data Type        | String                | Verify on a real EVE record | Not applicable                    |
| Required         | Optional              | Optional                    | Not defined                       |
| Example          | `Cabc123`             | Not confirmed               | Not applicable                    |
| Missing Behavior | Keep as unavailable   | Keep as unavailable         | Do not generate a `connection_id` |
| Evidence         | Preserve original log | Preserve original log       | `raw_ref`                         |

**Normalization Notes**
- Do not map `uid` to `event_id`. `event_id` is the ACID Event idempotency key (Section 16).
- `network_events` in the ERD has no `connection_id` column. Any addition to the Event contract requires Backend approval.

---

## 3. Source IP

| Property         | Zeek                    | Suricata            | ACID                |
| ---------------- | ----------------------- | ------------------- | ------------------- |
| Raw Field        | `id.orig_h` [Confirmed] | `src_ip`            | `source_ip` [ERD]   |
| Data Type        | String (IP address)     | String (IP address) | `varchar(45)` [ERD] |
| Required         | Yes                     | Yes                 | Yes                 |
| Example          | `10.10.10.20`           | `10.10.10.20`       | `10.10.10.20`       |
| Missing Behavior | Reject                  | Reject              | Reject              |
| Evidence         | `raw_ref`               | `raw_ref`           | `raw_ref`           |

**Normalization Rules**
- Map Zeek `id.orig_h` and Suricata `src_ip` to ACID `source_ip`.
- Validate that the value is a valid IPv4 or IPv6 address.
- Reject events with a missing or invalid source IP.

---

## 4. Destination IP

| Property         | Zeek                    | Suricata            | ACID                   |
| ---------------- | ----------------------- | ------------------- | ---------------------- |
| Raw Field        | `id.resp_h` [Confirmed] | `dest_ip`           | `destination_ip` [ERD] |
| Data Type        | String (IP address)     | String (IP address) | `varchar(45)` [ERD]    |
| Required         | Yes                     | Yes                 | Yes                    |
| Example          | `10.10.10.30`           | `10.10.10.30`       | `10.10.10.30`          |
| Missing Behavior | Reject                  | Reject              | Reject                 |
| Evidence         | `raw_ref`               | `raw_ref`           | `raw_ref`              |

**Normalization Rules**
- Map Zeek `id.resp_h` and Suricata `dest_ip` to ACID `destination_ip`.
- Validate that the value is a valid IPv4 or IPv6 address.
- Reject events with a missing or invalid destination IP.

---

## 5. Source Port

| Property         | Zeek                 | Suricata            | ACID                  |
| ---------------- | -------------------- | ------------------- | --------------------- |
| Raw Field        | `id.orig_p` [Verify] | `src_port` [Verify] | `source_port` [ERD]   |
| Data Type        | Number (port)        | Number (port)       | `int`, nullable [ERD] |
| Required         | Optional             | Optional            | Optional              |
| Example          | `40122`              | `40122`             | `40122`               |
| Missing Behavior | Store NULL           | Store NULL          | Store NULL            |
| Evidence         | `raw_ref`            | `raw_ref`           | `raw_ref`             |

**Normalization Rules**
- Validate that the value is within 0–65535.
- If the source port is missing, store NULL instead of rejecting the event.
- For ICMP records see Section 6.1.

---

## 6. Destination Port

| Property         | Zeek                                         | Suricata                                     | ACID                               |
| ---------------- | -------------------------------------------- | -------------------------------------------- | ---------------------------------- |
| Raw Field        | `id.resp_p` [Verify]                         | `dest_port` [Verify]                         | `destination_port` [ERD]           |
| Data Type        | Number (port)                                | Number (port)                                | `int`, nullable [ERD]              |
| Required         | **Yes for TCP/UDP**, not applicable for ICMP | **Yes for TCP/UDP**, not applicable for ICMP | **Yes for TCP/UDP**, NULL for ICMP |
| Example          | `22`                                         | `22`                                         | `22`                               |
| Missing Behavior | Reject (TCP/UDP)                             | Reject (TCP/UDP)                             | Reject (TCP/UDP)                   |
| Evidence         | `raw_ref`                                    | `raw_ref`                                    | `raw_ref`                          |

**Normalization Rules**
- Validate that the value is within 0–65535.
- Reject TCP/UDP events with a missing or invalid destination port.
- For ICMP the requirement does not apply (see Section 6.1).

### 6.1 Protocol-Specific Port Handling

**ICMP records**
- Set `source_port` and `destination_port` to `NULL`.
- Map Zeek `id.orig_p` to `icmp_type` and Zeek `id.resp_p` to `icmp_code`.
- Map Suricata `icmp_type` and `icmp_code` directly.
- `icmp_type` and `icmp_code` are `tinyint` (0–255) in the ERD [ERD].
- **ICMP events are never counted as destination ports** by the Port Scan detector (Blue decision).

**TCP and UDP records**
- `destination_port` is required. Set `icmp_type` and `icmp_code` to `NULL`.
- Treat a TCP/UDP record without `destination_port` as malformed. Do not send malformed records as ACID Events (Section 20).

**Port validation rules**
- Port `0` is a valid value. Never use `0` to mean "missing". Use `NULL`.

**ICMP persistence**
- The ERD now has `destination_port` nullable and has `icmp_type` / `icmp_code`, so ICMP events can be stored. The earlier restriction "ICMP is parsed but not sent" is removed.

---

## 7. Protocol

| Property         | Zeek                | Suricata  | ACID               |
| ---------------- | ------------------- | --------- | ------------------ |
| Raw Field        | `proto`             | `proto`   | `protocol`         |
| Data Type        | String              | String    | `varchar(8)`       |
| Required         | Yes                 | Yes       | Yes                |
| Example          | `tcp`               | `TCP`     | `tcp`              |
| Missing Behavior | Reject              | Reject    | Reject             |
| Evidence         | `raw_ref`           | `raw_ref` | `raw_ref`          |

**Value normalization**

| Raw value                                     | ACID `protocol`                 |
| --------------------------------------------- | ------------------------------- |
| Zeek `tcp`, Suricata `TCP`                    | `tcp`                           |
| Zeek `udp`, Suricata `UDP`                    | `udp`                           |
| Zeek `icmp`, Suricata `ICMP`                  | `icmp`                          |
| Suricata `IPv6-ICMP`                          | `icmp` [Proposed, D-07]         |
| Anything else (e.g. Zeek `unknown_transport`) | Reject (`UNSUPPORTED_PROTOCOL`) |

**Normalization Rules**
- Lowercase all values, then apply the table above.
- The allowed set is exactly `tcp | udp | icmp` [ERD] and must match the `protocol` enum in `event.schema.json` (D-03).
- `protocol` is always the **transport** protocol. The application protocol goes in `service` (Section 7.1).

### 7.1 Service

| Property         | Zeek `conn.log`    | Zeek `ssh.log`     | Suricata `flow`      | ACID                          |
| ---------------- | ------------------ | ------------------ | -------------------- | ----------------------------- |
| Raw Field        | `service` [Verify] | not in log         | `app_proto` [Verify] | `service` [ERD]               |
| Data Type        | String             | Not applicable     | String               | `varchar(32)`, nullable [ERD] |
| Required         | No                 | Set by ACID        | No                   | No                            |
| Example          | `ssh`              | `"ssh"` (constant) | `ssh`                | `ssh`                         |
| Missing Behavior | Store NULL         | Constant `"ssh"`   | Store NULL           | Store NULL                    |

**Rules**
- For `authentication_attempt` events from `ssh.log`, `service` is the constant `"ssh"` (Section 18).
- For `conn.log` and `flow` events, `service` is **optional context only**. Zeek may write a comma-separated list (for example `ssl,http`); store the value as written, lowercase, and never use it as detector input in Term 1 [Proposed, D-16].
- The Port Scan detector must not depend on `service`: a scanned closed port has no service by definition.

---

## 8. Connection State

| Property         | Zeek                  | Suricata                                            | ACID                         |
| ---------------- | --------------------- | --------------------------------------------------- | ---------------------------- |
| Raw Field        | `conn_state` [Verify] | No equivalent (`flow.state` is a different concept) | `connection_state` [ERD]     |
| Data Type        | String                | Not applicable                                      | `varchar(8)`, nullable [ERD] |
| Required         | No                    | No                                                  | No                           |
| Example          | `S0`, `REJ`, `SF`     | Not applicable                                      | `S0`                         |
| Missing Behavior | Store NULL            | Store NULL                                          | Store NULL                   |
| Evidence         | `raw_ref`             | `raw_ref`                                           | `raw_ref`                    |

**Known Zeek values:** `S0`, `S1`, `SF`, `REJ`, `S2`, `S3`, `RSTO`, `RSTR`, `RSTOS0`, `RSTRH`, `SH`, `SHR`, `OTH`. An unknown value is stored as NULL and does not reject the event. The longest known value is 6 characters, so `varchar(8)` is sufficient.

**Why this field exists**
- `S0` (connection attempt with no reply) and `REJ` (attempt rejected) are the strongest connection-level evidence of scanning. They help separate a port scan from heavy but legitimate multi-port use.
- The ERD note matches this map: the value is NULL for Suricata and for `ssh.log` events.
- The Port Scan detector design (W1-BL-04) can therefore use and explain connection state.

---

## 9. Duration

| Property         | Zeek                   | Suricata                                          | ACID                            |
| ---------------- | ---------------------- | ------------------------------------------------- | ------------------------------- |
| Raw Field        | `duration` [Confirmed] | `flow.age` [Verify], else `flow.end - flow.start` | `duration` [ERD]                |
| Data Type        | Number (seconds)       | Number (seconds)                                  | `float`, nullable, `>= 0` [ERD] |
| Required         | No                     | No                                                | No                              |
| Example          | `0.01`                 | `0.01`                                            | `0.01`                          |
| Missing Behavior | Store NULL             | Store NULL                                        | Store NULL                      |
| Evidence         | `raw_ref`              | `raw_ref`                                         | `raw_ref`                       |

**Normalization Rules**
- Store duration in seconds only when the source provides a verified value in seconds.
- Suricata: use `flow.age` if it exists in our EVE records; otherwise compute `flow.end - flow.start`; otherwise NULL.
- If duration is missing **or negative**, store NULL (the ERD requires `>= 0`). A negative value does not reject the event.

---

## 10. Source Packets

| Property         | Zeek                 | Suricata                      | ACID                     |
| ---------------- | -------------------- | ----------------------------- | ------------------------ |
| Raw Field        | `orig_pkts` [Verify] | `flow.pkts_toserver` [Verify] | `source_packets` [ERD]   |
| Data Type        | Number               | Number                        | `bigint`, nullable [ERD] |
| Required         | No                   | No                            | No                       |
| Missing Behavior | Store NULL           | Store NULL                    | Store NULL               |
| Evidence         | `raw_ref`            | `raw_ref`                     | `raw_ref`                |

## 11. Destination Packets

| Property         | Zeek                 | Suricata                      | ACID                        |
| ---------------- | -------------------- | ----------------------------- | --------------------------- |
| Raw Field        | `resp_pkts` [Verify] | `flow.pkts_toclient`          | `destination_packets`       |
| Data Type        | Number               | Number                        | `bigint`, nullable          |
| Required         | No                   | No                            | No                          |
| Missing Behavior | Store NULL           | Store NULL                    | Store NULL                  |
| Evidence         | `raw_ref`            | `raw_ref`                     | `raw_ref`                   |

**Normalization Rules (Sections 10 and 11)**
- If no verified packet count is available, or the value is negative, store NULL.
- Directional values (originator vs responder) are preserved through `raw_ref`.

---

## 12. Source Bytes

| Property         | Zeek                             | Suricata                       | ACID                     |
| ---------------- | -------------------------------- | ------------------------------ | ------------------------ |
| Raw Field        | `orig_ip_bytes`                  | `flow.bytes_toserver`          | `source_bytes` [ERD]     |
| Data Type        | Number (bytes)                   | Number (bytes)                 | `bigint`, nullable [ERD] |
| Required         | No                               | No                             | No                       |
| Missing Behavior | Store NULL                       | Store NULL                     | Store NULL               |
| Evidence         | `raw_ref`                        | `raw_ref`                      | `raw_ref`                |

## 13. Destination Bytes

| Property         | Zeek                             | Suricata                       | ACID                      |
| ---------------- | -------------------------------- | ------------------------------ | ------------------------- |
| Raw Field        | `resp_ip_bytes`                  | `flow.bytes_toclient`          | `destination_bytes` [ERD] |
| Data Type        | Number (bytes)                   | Number (bytes)                 | `bigint`, nullable [ERD]  |
| Required         | No                               | No                             | No                        |
| Missing Behavior | Store NULL                       | Store NULL                     | Store NULL                |
| Evidence         | `raw_ref`                        | `raw_ref`                      | `raw_ref`                 |

**Normalization Rules (Sections 12 and 13)**
- Zeek `orig_bytes` / `resp_bytes` count **payload only**. Suricata `bytes_toserver` / `bytes_toclient` count whole packets. They are not equivalent.
- `orig_ip_bytes` / `resp_ip_bytes` (IP-level bytes) are the closer match, so the proposal is to use them. The exact layer Suricata counts must be verified on a real EVE record.
- Whichever Zeek field is chosen, it must be documented here and used consistently.
- If no verified byte count is available, or the value is negative, store NULL.

---

## 14. Sensor ID

| Property         | Zeek                                  | Suricata                              | ACID                                                    |
| ---------------- | ------------------------------------- | ------------------------------------- | ------------------------------------------------------- |
| Raw Field        | Configured sensor identifier          | Configured sensor identifier          | `sensor_id` [ERD]                                       |
| Data Type        | String                                | String                                | `varchar(64)`, foreign key to `sensors.sensor_id` [ERD] |
| Required         | Yes                                   | Yes                                   | Yes                                                     |
| Example          | `zeek-01`                             | `suricata-01`                         | `zeek-01` / `suricata-01`                               |
| Missing Behavior | Reject if identity cannot be resolved | Reject if identity cannot be resolved | Reject                                                  |
| Evidence         | `raw_ref`                             | `raw_ref`                             | `raw_ref`                                               |

**Normalization Rules**
- Assign the configured ACID sensor identifier to each event based on its collection source.
- Do not use the generic type (`zeek`, `suricata`) as a substitute. The type lives in `sensors.sensor_type`, not in the event.
- The sensor registry is the `sensors` table in the ERD [ERD]. Registered values for Term 1: `zeek-01` and `suricata-01`. Any other value is rejected (`UNKNOWN_SENSOR_ID`).
- **Offline replay runs** (PCAP analyzed on the analysis workstation, see `sensor-runbook.md`) use the same identifiers: Zeek output is `zeek-01`, Suricata output is `suricata-01`. The identifier names the sensor **role**, not the machine the replay ran on [Proposed, confirm with Backend].
- The JSON field name is `sensor_id`; confirm it in `event.schema.json`.

---

## 15. Raw Reference

| Property         | Zeek                               | Suricata                              | ACID                               |
| ---------------- | ---------------------------------- | ------------------------------------- | ---------------------------------- |
| Raw Field        | Original log reference             | Original log reference                | `raw_ref`                          |
| Data Type        | String                             | String                                | `varchar(512)`, **NOT NULL** [ERD] |
| Required         | **Yes**                            | **Yes**                               | **Yes**                            |
| Example          | `zeek://scan_01/conn.log#line-101` | `suricata://scan_01/eve.json#line-42` | same                               |
| Missing Behavior | Reject (`MISSING_RAW_REF`)         | Reject (`MISSING_RAW_REF`)            | Reject                             |
| Evidence         | Reference to original Zeek log     | Reference to original Suricata log    | `raw_ref`                          |

**Normalization Rules**
- Format: `<sensor-type>://<dataset>/<log-file>#line-<n>`. `<n>` is the 1-based line number in the JSON log file. `<dataset>` is the scenario or fixture name (for example `scan_01`) and equals `ingest_runs.scenario` in the ERD [ERD].
- `<log-file>` examples: `conn.log`, `ssh.log`, `eve.json`.
- `<n>` counts **every line of the file**, including lines the parser skips (for Suricata: `stats`, `alert`, `dns`, ... lines in `eve.json`).
- The log file must not be edited, filtered, or re-sorted after it is generated. Otherwise the line numbers no longer point to the same record.
- `raw_ref` is a pointer to the original record, not the record itself.
- **Changed in v0.3:** `raw_ref` is required. The ERD defines it as NOT NULL in both `network_events` and `dataset_records`, and traceability is a core ACID principle. If the reference cannot be built, the record goes to quarantine (Section 20).

---

## 16. ACID-Generated and Backend-Generated Fields

### 16.1 event_id

| Property    | Value                                                                                           |
| ----------- | ----------------------------------------------------------------------------------------------- |
| Source      | Generated by ACID, not by Zeek or Suricata                                                      |
| Computed by | **Parser** (proposed). Backend validates the format `^evt_[0-9a-f]{32}$`                        |
| Purpose     | Event identification and idempotency (deterministic key, BE-04)                                 |


The Parser generates event_id using SHA-256 over all eight fields joined with |:
fields = [
    sensor_id,
    timestamp,
    event_type,
    source_ip,
    source_port,
    destination_ip,
    destination_port,
    protocol,
    icmp_type,
    icmp_code
]
canonical = "|".join(
    "" if x is None else str(x)
    for x in fields
)
event_id = "evt_" + sha256(canonical.encode("utf-8")).hexdigest()[:32]

**Notes**
- `raw_ref` is **not** part of the hash, so the same event keeps the same ID even if the dataset name changes.
- The old rule (SHA-256 over `sensor_id` only) would give every event from one sensor the same ID. Hashing over the fields above gives one ID per connection.
- The same input must always give the same `event_id`. Replaying the same PCAP twice must produce identical IDs.
- Any change to this rule changes every `event_id`. Golden test values must be regenerated at the same time.




### 16.2 event_version

| Property | Value                                 |
| -------- | ------------------------------------- |
| Source   | Assigned by ACID                      |
| Example  | `"1.0"`                               |
| Type     | `varchar(8)` [ERD]                    |
| Purpose  | Identifies the Event Contract version |

**Versioning rules**
- Use `"1.0"` for the initial Event Contract.
- Additive optional fields stay within `1.x`. Breaking changes require `contracts/v2/`.

### 16.3 pcap_reference [Proposed, D-14]

| Property   | Value                                                                         |
| ---------- | ----------------------------------------------------------------------------- |
| ACID field | `pcap_reference` [ERD]                                                        |
| Type       | `varchar(512)`, nullable. **Path only: the PCAP stays in file storage** [ERD] |
| Source     | Not in Zeek or Suricata logs. Derived from the dataset                        |
| Required   | No (NULL when no PCAP exists for the dataset, for example hand-made fixtures) |

**Rules**
- Use a **stable logical name**, not a machine path: `<dataset>.pcap` (for example `scan_01.pcap`). Do not store `$HOME/...` paths from the runbook.
- The PCAP SHA256 is recorded in the sensor-runbook run record (Section 7 of the runbook), not in the Event.
- Proposal: the parser fills it when the dataset has a known PCAP; Backend maps the logical name to the real storage location. Red 1 keeps `lab/labels-template.csv` (`pcap_path`) consistent with this name.
- Never commit PCAP files to Git.

### 16.4 Fields generated by the Backend (not by the parser)

| ERD field       | Set by  | Note                                                                        |
| --------------- | ------- | --------------------------------------------------------------------------- |
| `ingest_run_id` | Backend | Links the event to one ingest run (`ingest_runs`). Not in the parser output |
| `created_at`    | Backend | Insert time. Never used as an event timestamp                               |

---

## 17. Event Type

| `event_type`             | Produced from                    | Condition                                     |
| ------------------------ | -------------------------------- | --------------------------------------------- |
| `network_connection`     | Zeek `conn.log`, Suricata `flow` | Every valid connection or flow record         |
| `authentication_attempt` | Zeek `ssh.log`                   | `auth_success` is present (`true` or `false`) |

The allowed values are exactly `network_connection | authentication_attempt` [ERD]. They must match the `event_type` enum in `event.schema.json`.

---

## 18. SSH Event Fields

### 18.1 Zeek `ssh.log` mapping

| ACID field         | Zeek `ssh.log` source                                                      | Rule                                                                       |
| ------------------ | -------------------------------------------------------------------------- | -------------------------------------------------------------------------- |
| `timestamp`        | `ts`                                                                       | As Section 1                                                               |
| `source_ip`        | `id.orig_h`                                                                | As Section 3                                                               |
| `source_port`      | `id.orig_p`                                                                | As Section 5                                                               |
| `destination_ip`   | `id.resp_h`                                                                | As Section 4                                                               |
| `destination_port` | `id.resp_p`                                                                | As Section 6                                                               |
| `protocol`         | not in `ssh.log`                                                           | Constant `tcp`                                                             |
| `service`          | not in `ssh.log`                                                           | Constant `"ssh"` (Section 7.1)                                             |
| `outcome`          | `auth_success`                                                             | `true` → `success`, `false` → `failure`; missing → see rule below          |
| `username`         | **not available**                                                          | Always `null` from Zeek (SSH is encrypted, Zeek does not see the username) |
| *(raw only)*       | `auth_attempts`, `client`, `server`, `version`, `direction`, cipher fields | Preserved through `raw_ref`, not in Event v1                               |

### 18.2 Rules

- A row in `ssh.log` is one SSH **connection**, not one login attempt. `auth_attempts` counts attempts inside that connection. All of this must be verified on a real `ssh.log` from `scan_02` [Verify].
- **Missing `auth_success`:** emit a `network_connection` event with `outcome = null`. Never infer an outcome. An event declared `authentication_attempt` without `outcome` is invalid and is quarantined (`AUTH_OUTCOME_MISSING`).
- `outcome` must be `success` or `failure` [ERD]. `service` must be `"ssh"`.
- **Never store** passwords, hashes, private keys, or real credentials. This also applies to fixtures committed to Git. `username` in the ERD is "lab account only" and is NULL from Zeek.
- **Suricata:** `event_type = ssh` records contain banners, not authentication results [Verify]. Suricata SSH records are therefore `network_connection` events with `outcome = null` and are not used to count failed attempts.
- **Counting rule for the SSH Brute Force detector (D-10, Blue decision):** the base unit is one failed `authentication_attempt` event, which is one failed connection. This matches the detection metric `failed_auth_attempts` in the ERD [ERD]. Weighting by `auth_attempts` is possible only if the contract adds that field, so decide after seeing a real `scan_02` `ssh.log`.
- One real SSH connection can appear twice: as a `network_connection` event (from `conn.log`) and as an `authentication_attempt` event (from `ssh.log`). They have different `event_type`, so they get different `event_id` values. The Port Scan detector counts only `network_connection`; the SSH detector counts only `authentication_attempt`. They never double count each other.

### 18.3 Network Connection events

| Property     | Value                |
| ------------ | -------------------- |
| `event_type` | `network_connection` |
| `outcome`    | `null`               |
| `username`   | `null`               |

- Do not infer an authentication outcome from a network connection event alone.

**SSH representation:** `protocol = tcp` plus `service = "ssh"`. The ERD allows only `tcp | udp | icmp` in `protocol` and has a separate `service` column. The Blue Team guide example with `protocol: "ssh"` is outdated and must not be used.

---

## 19. Cross-Sensor Duplicate Policy [Proposed, D-08]

The same connection can be reported by both Zeek and Suricata.

1. A detector counts events from **one `sensor_id` only** per Detection. It never sums events across sensors.
2. In Term 1 the primary source is Zeek (`conn.log` for Port Scan, `ssh.log` for SSH Brute Force). Suricata events are parsed and stored and may be referenced as corroborating evidence, but they are not counted.
3. **Why:** double counting inflates thresholds (especially failed SSH attempts) and creates duplicate evidence.


---

## 20. Rejected Records (Quarantine)

"Reject" in this document means: the row is **not** sent as an Event, and it is recorded, never silently dropped.

| Reason code                                    | Trigger                                                 |
| ---------------------------------------------- | ------------------------------------------------------- |
| `MALFORMED_JSON`                               | The log line cannot be parsed                           |
| `MISSING_TIMESTAMP`                            | No usable timestamp                                     |
| `INVALID_SOURCE_IP` / `INVALID_DESTINATION_IP` | Missing or not a valid IP                               |
| `MISSING_DESTINATION_PORT`                     | TCP/UDP record without destination port                 |
| `PORT_OUT_OF_RANGE`                            | Port outside 0–65535                                    |
| `UNSUPPORTED_PROTOCOL`                         | Protocol not in the Section 7 table                     |
| `MISSING_SENSOR_ID` / `UNKNOWN_SENSOR_ID`      | Sensor identity cannot be resolved or is not registered |
| `MISSING_RAW_REF`                              | `raw_ref` cannot be built (new in v0.3)                 |
| `AUTH_OUTCOME_MISSING`                         | `authentication_attempt` without `outcome`              |

- Every quarantined row keeps its reason code and `raw_ref` (when one can be built).
- Each parser run prints a summary: total rows, parsed events, quarantined rows per reason code.
- Quarantine file location is decided with the parser skeleton (W1-BL-03).

**Relation to the Backend `dataset_records` table (D-13)**
- The ERD has `dataset_records` with `status = accepted | rejected | duplicate` and a `rejection_reason`. Its note describes `rejected` as a **schema validation error found by the Backend**.
- Blue proposal: parser-side quarantine stays local (`rejected.jsonl`) and is **not** sent as events. The Backend's `rejected` status covers records that reach it and fail contract validation. Ask Backend whether parser-side counts should also be reported to the ingest run.
- `duplicate` in `dataset_records` is a Backend status for an `event_id` that already exists (for example the same dataset ingested twice). The parser does not produce it.

---

## 21. Mapping Test Cases (for AI 2)

| Case                        | Input                                | Expected result                                                             |
| --------------------------- | ------------------------------------ | --------------------------------------------------------------------------- |
| Valid Zeek TCP connection   | `proto=tcp`, all IPs and ports valid | One `network_connection` Event                                              |
| Suricata uppercase protocol | `proto=TCP`                          | `protocol = tcp`                                                            |
| Suricata IPv6 ICMP          | `proto=IPv6-ICMP`                    | `protocol = icmp` (D-07)                                                    |
| Zeek ICMP                   | `proto=icmp`                         | NULL ports, `icmp_type` / `icmp_code` filled                                |
| Port 0                      | `id.resp_p = 0`                      | Valid, stored as `0`                                                        |
| Port out of range           | `id.resp_p = 70000`                  | Quarantine `PORT_OUT_OF_RANGE`                                              |
| Missing source IP           | no `id.orig_h`                       | Quarantine `INVALID_SOURCE_IP`                                              |
| Missing timestamp           | no `ts`                              | Quarantine `MISSING_TIMESTAMP`                                              |
| Unsupported protocol        | `proto=unknown_transport`            | Quarantine `UNSUPPORTED_PROTOCOL`                                           |
| Unregistered sensor         | `sensor_id = zeek-99`                | Quarantine `UNKNOWN_SENSOR_ID`                                              |
| Missing `raw_ref`           | reference cannot be built            | Quarantine `MISSING_RAW_REF`                                                |
| Negative duration           | `duration = -1`                      | Event kept, `duration = NULL`                                               |
| Unknown `conn_state`        | `conn_state = XYZ`                   | Event kept, `connection_state = NULL`                                       |
| `conn.log` with `service`   | `service = ssh`                      | `service = ssh`, event type unchanged                                       |
| SSH failure                 | `auth_success=false`                 | `authentication_attempt`, `outcome=failure`, `username=null`, `service=ssh` |
| SSH success                 | `auth_success=true`                  | `authentication_attempt`, `outcome=success`                                 |
| SSH without `auth_success`  | field missing                        | `network_connection`, `outcome=null`                                        |
| Replay twice                | same PCAP, same config               | Identical `event_id` values                                                 |

---


---

