# AI Preparation for ACID

## 1. Completed research

### Why public IDS datasets were investigated

Public intrusion detection datasets provide labeled traffic for exploratory analysis, preprocessing design, and controlled benchmarking. They help the AI team study label handling and flow features and support machine-learning experiments as part of ACID preparation. Public data is supplementary research evidence; it does not demonstrate that ACID detects attacks in its own environment.

### Dataset selection

| Dataset    | Role in ACID                      | Reason for selection                                                                                                                                                                     | Main limitation for ACID                                                                                                                                                           |
| ---------- | --------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| CICIDS2017 | Primary exploratory dataset       | Contains benign flows and explicit `PortScan` and `SSH-Patator` labels, matching the initial ACID scenarios. Its publisher provides labeled flow CSVs and corresponding packet captures. | Captured in a specific 2017 lab environment. The initial ACID experiment uses extracted flow records, and results may not generalize to ACID’s lab or other networks.              |
| UNSW-NB15  | Secondary benchmark               | Provides benign traffic and a broader set of attack categories, including `Reconnaissance`, for comparison across datasets.                                                              | Its broad categories do not establish that a prediction is specifically SSH brute force. The capture environment and feature generation also differ from ACID’s.                   |
| NSL-KDD    | Historical and academic reference | Useful for comparing with earlier intrusion-detection research and connection-level attack labels such as `portsweep`, `ipsweep`, and `nmap`.                                            | It is an older benchmark and is not a representative substitute for modern network traffic or ACID live-lab evidence. Its `guess_passwd` label does not identify SSH specifically. |

CICIDS2017 was selected for the initial exploratory experiment because its labels directly support the Port Scan and SSH brute-force scenarios. The preparation work uses its CSV flow records.

### Label mapping and ATT&CK references

The CICIDS source labels are trimmed and lowercased before mapping:

| CICIDS2017 source label | ACID label       | ATT&CK technique                   | Mapping rationale                                             |
| ----------------------- | ---------------- | ---------------------------------- | ------------------------------------------------------------- |
| `benign`                | `benign`         | —                                  | Normal traffic is the benign class.                           |
| `portscan`              | `port_scan`      | `T1046` — Network Service Scanning | The source label explicitly identifies port scanning.         |
| `ssh-patator`           | `ssh_bruteforce` | `T1110.001` — Password Guessing    | The source label explicitly identifies SSH password guessing. |

`ftp-patator` is FTP brute force and is not mapped to SSH brute force. Web brute-force labels are also excluded from the SSH class. Other source labels are excluded from the initial three-class experiment; unrecognized labels should be rejected rather than silently mapped.

The MITRE mappings describe the behavior represented by the dataset label. They do not replace ACID’s evidence-based detection or analyst validation.

## 2. Completed preprocessing

### Data preparation

The CICIDS2017 preparation code:

1. Reads and combines the supplied CSV files.
2. Normalizes column names and source label text.
3. Counts and removes rows with missing values and duplicate rows.
4. Removes rows containing infinite numeric values and negative numeric values, except for the two initial-window byte fields.
5. Maps `benign`, `portscan`, and `ssh-patator` to the ACID labels and filters the experiment to those three classes.
6. Creates a stratified 70/30 train/test split with random seed `42`.
7. Writes `train.csv`, `test.csv`, a copy of the label-mapping fixture, and a JSON preprocessing report.

The model is trained using only six selected flow features. The preprocessing pipeline uses saved feature metadata to keep model inputs consistent.

The first recorded command-line run found eight input CSV files and reached report generation, then stopped because NumPy integer values could not be serialized to JSON. The report-writing code was updated to convert NumPy scalar values. A later modeling run used the selected three-class data.

### Processed class distribution and encoding

The selected three-class dataset used for model training contains:

| Encoded value | Label            |   Samples |
| ------------: | ---------------- | --------: |
|             0 | `benign`         | 2,092,335 |
|             1 | `port_scan`      |    90,694 |
|             2 | `ssh_bruteforce` |     3,217 |

The `LabelEncoder.classes_` order is `benign`, `port_scan`, `ssh_bruteforce`, mapping these labels to integer values 0, 1, and 2, respectively. These counts describe the selected processed classes. The supplied source data counts include 2,273,097 benign records and 5,897 `ssh-patator` records.

## 3. Optional baseline experiment

The optional baseline comparison used five-fold cross-validation and macro F1 to compare five classifiers. Reported scores and best parameters were:

| Model                | Best cross-validation macro F1 | Best parameters                      |
| -------------------- | -----------------------------: | ------------------------------------ |
| Random Forest        |                       0.986576 | `max_depth=None`, `n_estimators=100` |
| HistGradientBoosting |                       0.973165 | `max_iter=100`, `max_leaf_nodes=15`  |
| XGBoost              |                       0.986903 | `max_depth=3`, `n_estimators=100`    |
| LightGBM             |                       0.734774 | `n_estimators=100`, `num_leaves=15`  |
| CatBoost             |                       0.987971 | `depth=6`, `iterations=100`          |

## 4. Dataset limitations and generalization risks

- CICIDS2017 attack traffic was generated in a specific lab setup and period. ACID’s isolated lab may differ in hosts, services, traffic volume, and attack execution.
- Flow features summarize traffic and can omit packet-level details needed for some investigations. The dataset’s packet captures do not replace telemetry captured from ACID’s own live lab.
- The source classes are imbalanced, especially the SSH brute-force class. Metrics should be reported per class and interpreted with class imbalance in view.
- A random stratified split keeps class proportions similar, but it does not test generalization across different days, environments, or attack implementations. Related records from the same collection can appear in both splits.
- UNSW-NB15’s broad attack categories and NSL-KDD’s age and connection-record format limit their ability to establish performance on ACID’s specific live scenarios.
- Results from public data may guide research and model preparation; they do not establish production performance or replace ACID live-lab validation.

## 5. Term 2 future work

- Integrate an ML model into ACID’s detection pipeline.
- Test cross-dataset and cross-environment generalization.
- Add advanced feature engineering, drift monitoring, and behavioral memory.
- Explore an analyst assistant and ML-assisted triage.

## 6. Evidence boundary

- **ACID live-lab evidence:** Primary evidence that the Term 1 system detects Port Scan and SSH brute-force scenarios in ACID’s isolated lab.
- **Public dataset research:** Label analysis, preprocessing, data-quality validation, benchmarking, and AI/ML preparation.
- **Optional baseline experiment:** Exploratory result; it does not replace explainable detections or live-lab evidence.

## Sources

- [CICIDS2017 official dataset page](https://www.unb.ca/cic/datasets/ids-2017.html)
- [UNSW-NB15 official dataset page](https://research.unsw.edu.au/projects/unsw-nb15-dataset)
- [NSL-KDD official dataset page](https://www.unb.ca/cic/datasets/nsl.html)
- [MITRE ATT&CK T1046 — Network Service Scanning](https://attack.mitre.org/techniques/T1046/)
- [MITRE ATT&CK T1110.001 — Password Guessing](https://attack.mitre.org/techniques/T1110/001/)
