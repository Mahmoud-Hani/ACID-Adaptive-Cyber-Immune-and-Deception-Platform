# Port Scan Detector Design (W1-BL-04)

| Property       | Value |
|---             |---|
| Task ID        | W1-BL-04 |
| Owner          | Blue 1 |
| Receivers      | Backend, Red 2 |
| Reviewer       | Blue 2 |
| Status         | Draft (Week 1 design; not yet validated against a real `scan_01` fixture) |
| Detection type | `port_scan` |

---

## 1. Overview

The Port Scan detector turns many low-level `network_connection` Events into **one explainable Detection**. It does not raise an alert for every individual connection.

```
many network_connection Events
  -> group by (source_ip, destination_ip)
  -> sliding time window
  -> count distinct destination_port
  -> if count >= threshold
  -> ONE Detection + evidence_event_ids
```

### Why distinct ports, not connection count

| Case                       | Connections | Distinct ports | Verdict |
|---                         |---          |---             |---|
| `curl` to Nginx, 100 times | 100         | 1 (port 80)    | Normal usage |
| Scan of 1000 ports         | 1000        | 1000           | Port Scan |

The discriminating signal is the **diversity of destination ports**, not traffic volume.

### Scope

- **Term 1:** Vertical scan only (one source -> one target -> many ports). This matches `scan_01` (Kali `10.10.10.20` -> Debian `10.10.10.30`).
- **Horizontal scan** (one source -> many hosts -> one port) is **supported by the design but not implemented**. It is deferred to Term 2. The config can be extended later with a metric such as `distinct_destination_hosts` without changing the current shape.
- The detector must be **parameterized by `detection_type`** so `ssh_bruteforce` can reuse the same interface later (see TEAM_NOTICE_SSH).


## 2. Grouping and Detection Window

### Input filter

Only Events with `event_type = network_connection` are evaluated. `authentication_attempt` Events (SSH) are ignored by this detector.

### Grouping

```yaml
group_by:
  - source_ip
  - destination_ip
```

Each (source, target) pair is evaluated independently.

### Window type: sliding

A tumbling window can miss a scan that straddles two windows (for example 15 ports at the end of one window and 15 at the start of the next, with a threshold of 20). A sliding window avoids this.

Algorithm per group:

1. Sort the group's Events by `timestamp`.
2. Walk through the Events, keeping only those within the last `time_window_seconds`.
3. If `distinct_destination_ports` in the window reaches `distinct_port_threshold`, raise a Detection.
4. **De-duplication:** after a Detection is raised for a group, no new Detection is raised for that same group until the window count falls back below the threshold. This keeps one continuous scan as **one** Detection, which supports the MVP success metric of exactly one Incident per scan.

### Initial values

`time_window_seconds: 60` comes from the example in the Blue Team Role Guide, which states that example values must be documented and configurable. It is an **initial value** to be reviewed against the real `scan_01` data.

---

## 3. Metrics and Thresholds

### Primary metric

```
distinct_destination_ports
  = number of distinct destination_port values
    for the same (source_ip, destination_ip) pair
    inside the time window
```

A port contacted 50 times counts **once**.

### Supporting metrics (included in the Detection for explainability)

| Metric                       | Purpose                                                  |
|---                           |---                                                       |
| `total_connection_count`     | Size of the activity in the window                       |
| `distinct_destination_ports` | Primary metric                                           |
| `failed_state_count`         | Connections with state `S0` or `REJ` (section 4)         |
| `failed_state_ratio`         | `failed_state_count / total_connection_count`, or `null` |
| `window_start`, `window_end` | Timestamps of the first and last Event in the window     |

### Threshold

```yaml
distinct_port_threshold: 20
```

The comparison is inclusive: the Detection is raised when `distinct_destination_ports >= 20`.

**Rationale:** the threshold must be (1) below the number of ports `scan_01` will try, and (2) above normal lab traffic. Per `benign-traffic-plan.md`, normal SSH uses 1 port (22), normal web uses 1 port (80), so normal traffic to the victim touches at most 2 distinct ports. The value 20 matches the Role Guide example and is well above that.

**Limitation:** the actual `nmap` command and port count for `scan_01` have not been confirmed (see section 8). If `scan_01` tries fewer than 20 ports, the threshold must be lowered. This is why it is configurable.

---

## 4. Connection State Evidence (`S0` / `REJ`)

| State | Meaning                           | What it suggests                            |
|---    |---                                |---                                          |
| `S0`  | Connection attempt seen, no reply | Port likely filtered, or host not answering |
| `REJ` | Connection attempt rejected       | Port closed                                 |

A scanner probes many ports and most are not open, so these states are common during a scan.

### Decision: supporting evidence, not a requirement

The Detection decision is based on `distinct_destination_ports` alone. States only affect `confidence`.

Reasons:

1. A scan may also find open ports, so some connections will look normal.
2. Suricata may not expose connection state the same way. The field map requires verifying this against real fixtures.
3. Requiring the state could cause a real scan to be missed because of a log-format difference.

### Config

```yaml
failed_connection_states:
  - S0
  - REJ
state_is_required: false
```

The list is configurable. Other Zeek states (for example `RSTO`, `RSTR`) may be added only after checking the official Zeek documentation and the real `scan_01` logs.

### Missing state

| Situation                                                 | Behavior                                               |
|---                                                        |---                                                     |
| `connection_state` is `null` for all Events in the window | Detection is still raised; `failed_state_ratio = null` |
| `connection_state` exists for some Events                 | Ratio is computed only over Events that have it        |

Missing values are stored as `null`, never `0`, because `0` would falsely imply that no connections failed. This is consistent with the field map rule that absence is represented by `NULL`.

---

## 5. Confidence, Severity and Why

### Severity vs. confidence

|              | Meaning                                            | Determined by        |
|---           |---                                                 |---                   |
| `confidence` | How strongly the evidence supports the explanation | Strength of evidence |
| `severity`   | Potential impact if the activity is real           | Type of activity     |

### Severity

```yaml
severity: medium
```

Fixed in Term 1. A port scan is reconnaissance, not compromise. Any dynamic risk scoring belongs to the Backend and is out of scope here.

### Confidence

| Condition                                                         | `confidence` |
|---                                                                |---           |
| Threshold reached, and `failed_state_ratio` is `null` or `< 0.50` | `0.60`       |
| Threshold reached, and `failed_state_ratio >= 0.50`               | `0.80`       |
| Threshold reached, and `failed_state_ratio >= 0.80`               | `0.90`       |

```yaml
confidence_rules:
  base: 0.60
  failed_ratio_medium: 0.50
  confidence_medium: 0.80
  failed_ratio_high: 0.80
  confidence_high: 0.90
```

**Limitations:**

- These are **initial design values**, not measured probabilities. `0.90` does not mean a calibrated 90% likelihood. Treat `confidence` as a relative score. Values will be reviewed against real `scan_01` data.
- The example Detection in the Blue Team Role Guide uses `0.92`; that is illustrative and is not required to match.
- CTI results must **not** change `confidence`. Per `docs/cti-limitations.md`, CTI is context, not proof.

### `why` text

The explanation is generated from the actual measured values and must describe only what the telemetry proves.

Template:

```
Source {source_ip} contacted {distinct_ports} distinct destination ports
on {destination_ip} within {window_seconds} seconds
(threshold: {threshold}). {failed_state_count} of {total_connections}
connections ended in S0 or REJ.
```

If state is unavailable, the last sentence becomes:

```
Connection state was not available in the source telemetry.
```

The text must not name a tool (for example "Nmap") or claim an "attack", because the logs show behavior, not the tool or intent.

---

## 6. Evidence Event IDs and Detection JSON

### Traceability chain

```
Detection
  -> evidence_event_ids
  -> Event (event_id)
  -> raw_ref
  -> original line in conn.log
```

### Evidence rules

1. Evidence is the set of `network_connection` Events for the same (source, target) pair inside the window that triggered the Detection.
2. Each `event_id` appears at most once (`deduplicate_evidence: true`).
3. Only `event_id` values of Events that actually exist may be listed. A Detection with no resolvable evidence is rejected (`evidence_required: true`).
4. If the number of Events exceeds `max_evidence_events`, keep:
   - the first and last Event in the window,
   - at least one Event per distinct `destination_port`,
   - and set `evidence_truncated: true`.
   The remaining Events are still counted in `total_connection_count`.

```yaml
max_evidence_events: 100
```

The value 100 is an initial design choice, not from a source. If the Backend defines a maximum array size, the Backend limit takes precedence.

### Detection JSON (proposed)

```json
{
  "detection_id": "det_scan_0001",
  "detection_type": "port_scan",
  "severity": "medium",
  "confidence": 0.90,
  "source_ip": "10.10.10.20",
  "destination_ip": "10.10.10.30",
  "window_start": "2026-11-20T12:00:01Z",
  "window_end": "2026-11-20T12:00:45Z",
  "metrics": {
    "distinct_destination_ports": 28,
    "total_connection_count": 30,
    "failed_state_count": 25,
    "failed_state_ratio": 0.83
  },
  "why": "Source 10.10.10.20 contacted 28 distinct destination ports on 10.10.10.30 within 44 seconds (threshold: 20). 25 of 30 connections ended in S0 or REJ.",
  "evidence_event_ids": ["evt_0001", "evt_0002", "evt_0003"],
  "evidence_truncated": false
}
```

All numeric values above are **illustrative**, not measurements. They will be replaced by real `scan_01` results.

### Which fields are new

| Field                                                       | Source                                      |
|---                                                          |---                                          |
| `detection_id`, `detection_type`, `severity`, `confidence`  | Blue Team Role Guide example                |
| `source_ip`, `destination_ip`, `window_start`, `window_end` | Blue Team Role Guide example                |
| `why`, `evidence_event_ids`                                 | Blue Team Role Guide example                |
| `distinct_ports` -> `metrics.distinct_destination_ports`    | Renamed and moved into `metrics`            |
| `metrics` (object), `evidence_truncated`                    | **New proposals, require Backend approval** |

Detection fields must not be changed silently. `metrics` and `evidence_truncated` are proposals to the Backend, not final contract fields.

### Constraints

- `detection_type` is `port_scan` now. Following the SSH notice, the contract enum becomes `["port_scan", "ssh_bruteforce"]`.
- The Detection must **not** contain an ATT&CK technique. Technique mapping is done later from evidence.
- The Detection must **not** contain CTI data.

---

## 7. Benign Negative Cases and Test Plan

### Benign traffic (from `lab/benign-traffic-plan.md`)

| Profile    | Command (from Kali)        | Distinct ports       | Expected     |
|---         |---                         |---                   |---           |
| Normal SSH | `ssh lab-user@10.10.10.30` | 1                    | No Detection |
| Normal Web | `curl http://10.10.10.30`  | 1                    | No Detection |
| Normal DNS | `nslookup google.com`      | 1 (different target) | No Detection |

### Test matrix

All tests are **planned**. None has been executed yet because no `scan_01` fixture exists.

| ID  | Case                                        | Expected result                       | Verifies |
|---  |---                                          |---                                    |---|
| T1  | `scan_01` with many ports (>= 20)           | Exactly one Detection                 | Core detection |
| T2  | Normal SSH session | No Detection           | Benign                                |
| T3  | Normal web browsing, repeated `curl`        | No Detection                          | Repeating one port is not a scan |
| T4  | Fewer ports than threshold (for example 10) | No Detection                          | Threshold works |
| T5  | Same source in two widely separated windows | No single merged Detection            | Window works |
| T6  | Duplicate `event_id` | No duplicate evidence| `deduplicate_evidence`                |
| T7  | Missing `source_ip` | Validation failure    | Required field                        |
| T8  | Continuous scan longer than one window      | Exactly one Detection                 | De-duplication (section 2) |
| T9  | `connection_state` is `null` for all Events | Detection raised, `confidence = 0.60` | State is supporting evidence |
| T10 | Only `authentication_attempt` Events        | No Port Scan Detection                | `network_connection` filter |
| T11 | 100 connections to a single port            | No Detection                          | Distinct count, not volume |
| T12 | Exactly 20 distinct ports                   | Detection raised                      | Inclusive threshold (`>=`) |

T1 to T10 are derived from the Port Scan test table in the Blue Team Role Guide plus cases that cover the decisions made here (T8 to T12).

### Proposed fixtures

Naming follows the Playbook rule (type first, then case):

```
blue-team/parser/fixtures/zeek-conn-portscan.log          (T1, T8, T12)
blue-team/parser/fixtures/zeek-conn-normal.log            (T2, T3, T11)
blue-team/parser/fixtures/zeek-conn-below-threshold.log   (T4)
blue-team/parser/fixtures/zeek-conn-missing-fields.log    (T7)
```

Fixtures are created with the parser work. This task covers the **design** of the tests only.

---

## 8. Limitations and Open Questions

### Final configuration

```yaml
port_scan:
  enabled: true
  detection_type: port_scan
  event_type_filter: network_connection
  group_by:
    - source_ip
    - destination_ip
  window_type: sliding
  time_window_seconds: 60
  distinct_port_threshold: 20
  failed_connection_states:
    - S0
    - REJ
  state_is_required: false
  severity: medium
  confidence_rules:
    base: 0.60
    failed_ratio_medium: 0.50
    confidence_medium: 0.80
    failed_ratio_high: 0.80
    confidence_high: 0.90
  evidence_required: true
  max_evidence_events: 100
  deduplicate_evidence: true
```

### Limitations

- The design is not validated against real data. The threshold, window and confidence values are initial and configurable.
- `confidence` is a relative score, not a calibrated probability.
- The detector describes behavior only. It does not identify the scanning tool or the intent.
- A slow scan spread over a period longer than `time_window_seconds` may stay below the threshold and not be detected.
- Horizontal scans are not covered in Term 1.
- Suricata `connection_state` availability is unverified.

### Open questions

| # | Question | Owner |
|---|---|---|
| 1 | What is the exact `nmap` command in `scan_01` and how many ports does it try? | Red 1 |
| 2 | Does the Backend approve `metrics` and `evidence_truncated` in Detection v1, and is there a maximum array size for evidence? | Backend |


### Handoff

- **Backend:** review section 6 (Detection shape) and open questions 2, 4 and 7.
- **Red 2:** review the Detection fields shown on the Dashboard (`why`, `severity`, `confidence`, `metrics`, `evidence_event_ids`).
