# Dataset Selection Decision

## Decision

| Dataset    | Role in ACID                 |
| ---------- | ---------------------------- |
| CICIDS2017 | Primary exploratory dataset  |
| UNSW-NB15  | Secondary benchmark          |
| NSL-KDD    | Historical/reference dataset |

This decision applies to the supplemental AI/ML preparation workstream. Public datasets support research, label analysis, preprocessing, data-quality validation, and an optional baseline experiment. They do not replace ACID isolated live-lab evidence, and machine learning is not a dependency for the Term 1 MVP.

## CICIDS2017 — Primary Exploratory Dataset

CICIDS2017 is the primary dataset because its labeled flow files include benign traffic and explicit `PortScan` and `SSH-Patator` labels. `SSH-Patator` provides a direct source label for the SSH brute-force scenario. The dataset also provides PCAP files, allowing packet-level inspection alongside flow-feature analysis. These properties align with the first exploratory experiment's focus on benign traffic, Port Scan, and SSH brute force.

The experiment will use the source labels `BENIGN`, `PortScan`, and `SSH-Patator`, mapped respectively to `benign`, `port_scan`, and `ssh_bruteforce`. `FTP-Patator` is FTP brute force and will remain distinct from SSH brute force.

## UNSW-NB15 — Secondary Benchmark

UNSW-NB15 provides a broader set of attack categories and both packet captures and CSV feature records, making it useful as a secondary benchmark for later comparisons. Its `Reconnaissance` category is broader than a dedicated `PortScan` label, and its `Exploits` category does not identify SSH brute force. Therefore, the standard category labels do not directly support the first experiment's two specific attack labels.

UNSW-NB15 will not be the primary dataset for the initial Port Scan and SSH brute-force baseline. It may be used for a separately documented benchmark when label mapping and experiment scope are defined.

## NSL-KDD — Historical/Reference Dataset

NSL-KDD is retained mainly for historical and academic comparison. It is derived from KDD'99 and contains connection-level records rather than raw packet captures. It includes scan-related labels such as `portsweep` and `nmap`, but it has no explicit SSH brute-force label; `guess_passwd` identifies password guessing without specifying SSH. These properties make it useful for historical reference, but unsuitable as the primary source for validating ACID's current SSH brute-force scenario.

## Relationship to Term 1 Detection

The Term 1 MVP remains based on explainable, evidence-based detection:

```text
Authorized Lab Attack
→ Zeek / Suricata Telemetry
→ Parser and Normalizer
→ Detection
→ Incident
→ MITRE ATT&CK Mapping
→ CTI Enrichment
→ Dashboard
```

Public dataset research and the optional baseline experiment are supplemental. They do not replace evidence that ACID detects the two scenarios in its isolated lab. Machine learning is not the only Term 1 detection mechanism and will not replace the explainable detection path.

## Scope of the Decision

- **Primary exploratory dataset:** CICIDS2017
- **Secondary benchmark:** UNSW-NB15
- **Historical/reference dataset:** NSL-KDD
- **Initial exploratory labels:** `BENIGN`, `PortScan`, and `SSH-Patator`
- **Production ML deployment:** Not required for the Term 1 MVP
- **Public datasets as live-lab evidence:** Not permitted; live-lab evidence remains primary
