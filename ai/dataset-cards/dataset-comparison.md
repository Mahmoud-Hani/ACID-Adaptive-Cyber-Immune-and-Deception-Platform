# Dataset Comparison

This section inventories the public IDS datasets considered for ACID’s AI/ML preparation work. Public datasets support research and experimentation; ACID’s isolated lab remains the primary source of evidence for the Term 1 scenarios.

## CICIDS2017

- **Source:** [Canadian Institute for Cybersecurity](https://www.unb.ca/cic/datasets/ids-2017.html)
- **Files:**
    - `Monday-WorkingHours.pcap_ISCX.csv`
    - `Tuesday-WorkingHours.pcap_ISCX.csv`
    - `Wednesday-workingHours.pcap_ISCX.csv`
    - `Thursday-WorkingHours-Morning-WebAttacks.pcap_ISCX.csv`
    - `Thursday-WorkingHours-Afternoon-Infilteration.pcap_ISCX.csv`
    - `Friday-WorkingHours-Morning.pcap_ISCX.csv`
    - `Friday-WorkingHours-Afternoon-PortScan.pcap_ISCX.csv`
    - `Friday-WorkingHours-Afternoon-DDos.pcap_ISCX.csv`
- **File type:** CSV flow records. PCAP files are also available.
- **Approximate CSV file sizes:**
    - `Monday-WorkingHours.pcap_ISCX.csv` — 168.7 MB
    - `Tuesday-WorkingHours.pcap_ISCX.csv` — 128.8 MB
    - `Wednesday-workingHours.pcap_ISCX.csv` — 214.7 MB
    - `Thursday-WorkingHours-Morning-WebAttacks.pcap_ISCX.csv` — 49.6 MB
    - `Thursday-WorkingHours-Afternoon-Infilteration.pcap_ISCX.csv` — 79.3 MB
    - `Friday-WorkingHours-Morning.pcap_ISCX.csv` — 55.6 MB
    - `Friday-WorkingHours-Afternoon-PortScan.pcap_ISCX.csv` — 73.3 MB
    - `Friday-WorkingHours-Afternoon-DDos.pcap_ISCX.csv` — 73.6 MB
- **Benign traffic:** Yes
- **Attack classes:** DoS Hulk, PortScan, DDoS, DoS GoldenEye, FTP-Patator, SSH-Patator, DoS Slowloris, DoS Slowhttptest, Bot, Web Attack – Brute Force, Web Attack – XSS, Infiltration, Web Attack – SQL Injection, and Heartbleed.
- **Port Scan:** Yes
- **SSH brute force:** Yes — labeled `SSH-Patator`
- **Data representation:** Both packet-based (PCAP) and flow-based (CSV)

**Intended use in ACID:** Primary exploratory dataset for analyzing benign traffic, Port Scan, and SSH brute-force labels. It can support label analysis, preprocessing, and an optional baseline experiment.

**Limitations for ACID scenarios:** The attack traffic comes from a specific lab environment, so results may not generalize to ACID’s isolated lab or other networks. CSV records contain extracted flow features and do not provide the packet-level evidence available in PCAP files.

## UNSW-NB15

- **Source:** [UNSW Research](https://research.unsw.edu.au/projects/unsw-nb15-dataset)
- **Files:**
    - `UNSW_NB15_training-set.csv`
    - `UNSW_NB15_testing-set.csv`
- **File type:** CSV feature records. PCAP files are also available.
- **Approximate CSV file sizes:**
    - `UNSW_NB15_training-set.csv` — 30.8 MB
    - `UNSW_NB15_testing-set.csv` — 14.7 MB
- **Benign traffic:** Yes, labeled `Normal`
- **Attack classes:** Generic, Exploits, Fuzzers, DoS, Reconnaissance, Analysis, Backdoor, Shellcode, and Worms.
- **Port Scan:** Yes — represented within the `Reconnaissance` category.
- **SSH brute force:** Not confirmed by the broad `Exploits` category.
- **Data representation:** Both packet-based (PCAP) and flow/feature-based

**Intended use in ACID:** Secondary benchmark for comparing preprocessing or detection results across a wider range of attack categories.

**Limitations for ACID scenarios:** The broad attack labels do not confirm specific techniques such as SSH brute force. The dataset’s environment and traffic may also differ from ACID’s scenarios.

## NSL-KDD

- **Source:** [Canadian Institute for Cybersecurity](https://www.unb.ca/cic/datasets/nsl.html)
- **Files in this copy:**
    - `kdd_training.csv`
    - `kdd_test.csv`
- **File type:** CSV connection records
- **Approximate file sizes:**
    - `kdd_training.csv` — 13.7 MB
    - `kdd_test.csv` — 3 MB
- **Benign traffic:** Yes, labeled `normal`
- **Attack classes:** `neptune`, `smurf`, `back`, `teardrop`, `pod`, `apache2`, `processtable`, `mailbomb`, `land`, `satan`, `ipsweep`, `portsweep`, `nmap`, `mscan`, `saint`, `warezclient`, `guess_passwd`, `warezmaster`, `snmpguess`, `snmpgetattack`, `httptunnel`, `multihop`, `imap`, `ftp_write`, `sendmail`, `phf`, `xlock`, `named`, `spy`, `xsnoop`, `buffer_overflow`, `rootkit`, `loadmodule`, `ps`, `perl`, and `xterm`.
- **Port Scan:** Yes — includes labels such as `portsweep`, `ipsweep`, and `nmap`.
- **SSH brute force:** No explicit SSH brute-force label. `guess_passwd` indicates password guessing but does not identify SSH.
- **Data representation:** Connection-level records; no packet captures

**Intended use in ACID:** Historical and academic reference for comparing results on connection-level features and older attack labels.

**Limitations for ACID scenarios:** NSL-KDD is an older dataset and does not contain packet captures. Its `guess_passwd` label does not establish that the traffic represents SSH brute force, so it cannot validate ACID’s SSH brute-force scenario.

## Evaluation Boundary

Use public datasets for research, label analysis, preprocessing, benchmarking, and optional baseline experiments. Use ACID’s isolated live lab as the primary evidence that the Term 1 system detects its two scenarios. Machine learning is not a dependency for the Term 1 MVP.
