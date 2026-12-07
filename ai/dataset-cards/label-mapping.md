# ACID Label Mapping

This mapping uses CICIDS2017’s `label` column. The source labels below use the lowercase values provided for this dataset. `detection_type` is the same normalized value as `acid_label`.

## Selected mappings

| Source column | Source label  | ACID label       | `detection_type` | MITRE technique | Meaning                  |
| ------------- | ------------- | ---------------- | ---------------- | --------------- | ------------------------ |
| `label`       | `benign`      | `benign`         | `benign`         | —               | Normal traffic           |
| `label`       | `portscan`    | `port_scan`      | `port_scan`      | `T1046`         | Network Service Scanning |
| `label`       | `ssh-patator` | `ssh_bruteforce` | `ssh_bruteforce` | `T1110.001`     | Password Guessing        |

`ssh-patator` is the SSH brute-force label. `ftp-patator` is FTP brute force and is not mapped to SSH brute force.

## Labels excluded from the initial ACID experiment

The initial experiment focuses on benign traffic, Port Scan, and SSH brute force. These other labels are excluded from that experiment:

- `dos hulk`
- `ddos`
- `dos goldeneye`
- `ftp-patator`
- `dos slowloris`
- `dos slowhttptest`
- `bot`
- `web attack-brute force`
- `web attack-xss`
- `infiltration`
- `web attack-sql injection`
- `heartbleed`

## Label-related columns

- `label` is the source class used for the mapping.
- `major_cat`, `sub_attack`, and `binary_cat` are label or target-related columns. They are not model input features.

## Handling labels and techniques

- Match source labels exactly, including spelling and case.
- Reject an unknown source label with `UNKNOWN_SOURCE_LABEL`; do not assign an ACID label automatically.
- Reject a known but excluded label with `EXCLUDED_SOURCE_LABEL` for the initial three-class experiment.
- A benign record has no MITRE technique.
- Accept only the technique IDs listed in the mapping. Reject invalid IDs, including `T9999`, with `INVALID_MITRE_TECHNIQUE`.

## MITRE technique references

| ID          | Technique name           |
| ----------- | ------------------------ |
| `T1046`     | Network Service Scanning |
| `T1110.001` | Password Guessing        |
