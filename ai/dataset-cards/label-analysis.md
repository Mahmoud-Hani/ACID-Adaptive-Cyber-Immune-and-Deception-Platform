## Dataset Label Analysis

This section records the unique source labels, their meanings, benign and attack labels, scan and brute-force labels, ambiguous labels, and their inclusion in the first ACID experiment.

The first exploratory experiment focuses on these normalized ACID labels using CICIDS2017:

- `benign`
- `port_scan`
- `ssh_bruteforce`

UNSW-NB15 is a secondary benchmark, and NSL-KDD is historical/reference data. Public datasets do not replace evidence from ACID's isolated live lab.

## CICIDS2017

### Unique Labels by Selected File

The source label column is `Label`. Label values vary by capture file.

| Selected file                                                 | Unique labels                                                                            |
| ------------------------------------------------------------- | ---------------------------------------------------------------------------------------- |
| `Monday-WorkingHours.pcap_ISCX.csv`                           | `BENIGN`                                                                                 |
| `Tuesday-WorkingHours.pcap_ISCX.csv`                          | `BENIGN`, `FTP-Patator`, `SSH-Patator`                                                   |
| `Wednesday-workingHours.pcap_ISCX.csv`                        | `BENIGN`, `DoS Hulk`, `DoS GoldenEye`, `DoS slowloris`, `DoS Slowhttptest`, `Heartbleed` |
| `Thursday-WorkingHours-Morning-WebAttacks.pcap_ISCX.csv`      | `BENIGN`, `Web Attack - Brute Force`, `Web Attack - XSS`, `Web Attack - Sql Injection`   |
| `Thursday-WorkingHours-Afternoon-Infilteration.pcap_ISCX.csv` | `BENIGN`, `Infiltration`                                                                 |
| `Friday-WorkingHours-Morning.pcap_ISCX.csv`                   | `BENIGN`, `Bot`                                                                          |
| `Friday-WorkingHours-Afternoon-PortScan.pcap_ISCX.csv`        | `BENIGN`, `PortScan`                                                                     |
| `Friday-WorkingHours-Afternoon-DDos.pcap_ISCX.csv`            | `BENIGN`, `DDoS`                                                                         |

### Label Meanings and Experiment Decision

| Exact source label           | Meaning                                  | First experiment                                          |
| ---------------------------- | ---------------------------------------- | --------------------------------------------------------- |
| `BENIGN`                     | Normal traffic                           | Include; map to `benign`                                  |
| `PortScan`                   | Port-scanning traffic                    | Include; map to `port_scan`                               |
| `SSH-Patator`                | SSH password brute-force traffic         | Include; map to `ssh_bruteforce`                          |
| `FTP-Patator`                | FTP password brute-force traffic         | Exclude; FTP brute force is distinct from SSH brute force |
| `DoS Hulk`                   | Hulk denial-of-service traffic           | Exclude                                                   |
| `DoS GoldenEye`              | GoldenEye denial-of-service traffic      | Exclude                                                   |
| `DoS slowloris`              | Slowloris denial-of-service traffic      | Exclude                                                   |
| `DoS Slowhttptest`           | Slow HTTP denial-of-service traffic      | Exclude                                                   |
| `DDoS`                       | Distributed denial-of-service traffic    | Exclude                                                   |
| `Bot`                        | Bot or botnet traffic                    | Exclude                                                   |
| `Web Attack - Brute Force`   | Web application brute-force traffic      | Exclude; not an SSH-specific label                        |
| `Web Attack - XSS`           | Cross-site scripting traffic             | Exclude                                                   |
| `Web Attack - Sql Injection` | SQL injection against a web application  | Exclude                                                   |
| `Infiltration`               | Infiltration activity                    | Exclude                                                   |
| `Heartbleed`                 | Heartbleed vulnerability exploit traffic | Exclude                                                   |

- **Benign label:** `BENIGN`
- **Port Scan label:** `PortScan`
- **SSH brute-force label:** `SSH-Patator`
- **FTP brute-force label:** `FTP-Patator`
- **Ambiguous/easily confused label:** `Web Attack - Brute Force` refers to a web attack and does not establish SSH brute force.
- **Excluded labels:** All labels above marked Exclude.

## UNSW-NB15

### Unique Labels by Selected File

The prepared files may contain a multiclass `attack_cat` column and a binary `label` column.

| Selected file                | Unique `attack_cat` labels                                                                                        | Unique binary `label` values |
| ---------------------------- | ----------------------------------------------------------------------------------------------------------------- | ---------------------------- |
| `UNSW_NB15_training-set.csv` | `Normal`, `Analysis`, `Backdoor`, `DoS`, `Exploits`, `Fuzzers`, `Generic`, `Reconnaissance`, `Shellcode`, `Worms` | `0`, `1`                     |
| `UNSW_NB15_testing-set.csv`  | `Normal`, `Analysis`, `Backdoor`, `DoS`, `Exploits`, `Fuzzers`, `Generic`, `Reconnaissance`, `Shellcode`, `Worms` | `0`, `1`                     |

### Label Meanings and Experiment Decision

| Exact source label | Meaning                                     | First experiment                                            |
| ------------------ | ------------------------------------------- | ----------------------------------------------------------- |
| `Normal`           | Normal traffic                              | Exclude; UNSW-NB15 is a secondary benchmark                 |
| `Analysis`         | Analysis or probing activity                | Exclude                                                     |
| `Backdoor`         | Backdoor activity                           | Exclude                                                     |
| `DoS`              | Denial-of-service activity                  | Exclude                                                     |
| `Exploits`         | Exploitation of vulnerabilities             | Exclude; this label does not identify SSH brute force       |
| `Fuzzers`          | Fuzzing activity                            | Exclude                                                     |
| `Generic`          | Generic attack category                     | Exclude                                                     |
| `Reconnaissance`   | Information gathering or probing            | Exclude; this broad category does not specify port scanning |
| `Shellcode`        | Shellcode-related activity                  | Exclude                                                     |
| `Worms`            | Worm-related activity                       | Exclude                                                     |
| `0`                | Normal traffic in the binary `label` column | Exclude; dataset is a secondary benchmark                   |
| `1`                | Attack traffic in the binary `label` column | Exclude; value does not identify the attack type            |

- **Benign label:** `Normal` in `attack_cat`; `0` in the binary `label` column.
- **Port Scan label:** No dedicated `PortScan` category; `Reconnaissance` is broad and does not specify a scan technique.
- **SSH brute-force label:** No dedicated SSH brute-force category.
- **Ambiguous labels:** `Reconnaissance` does not specify a scan technique; `Exploits` does not specify SSH brute force.
- **Excluded labels:** All UNSW-NB15 labels are excluded from the first experiment under the current dataset decision. Use UNSW-NB15 as a secondary benchmark only if separately approved and mapped.

## NSL-KDD

### Unique Labels by Selected File

The selected files are `kdd_training.csv` (training split) and `kdd_test.csv` (test split). NSL-KDD source labels are lowercase.

| Selected file                             | Unique labels                                                                                                                                                                                                                                                                                                                                                                                                                    |
| ----------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `kdd_training.csv` (standard `KDDTrain+`) | `normal`, `back`, `buffer_overflow`, `ftp_write`, `guess_passwd`, `imap`, `ipsweep`, `land`, `loadmodule`, `multihop`, `neptune`, `nmap`, `perl`, `phf`, `pod`, `portsweep`, `rootkit`, `satan`, `smurf`, `spy`, `teardrop`, `warezclient`, `warezmaster`                                                                                                                                                                        |
| `kdd_test.csv` (standard `KDDTest+`)      | `normal`, `apache2`, `back`, `buffer_overflow`, `ftp_write`, `guess_passwd`, `httptunnel`, `imap`, `ipsweep`, `land`, `loadmodule`, `mailbomb`, `mscan`, `multihop`, `named`, `neptune`, `nmap`, `perl`, `phf`, `pod`, `portsweep`, `processtable`, `ps`, `rootkit`, `saint`, `satan`, `sendmail`, `smurf`, `snmpgetattack`, `snmpguess`, `sqlattack`, `teardrop`, `udpstorm`, `warezmaster`, `xlock`, `xsnoop`, `xterm`, `worm` |

### Label Meanings and Experiment Decision

| Exact source label | Meaning                                           | First experiment                                      |
| ------------------ | ------------------------------------------------- | ----------------------------------------------------- |
| `normal`           | Normal traffic                                    | Exclude; NSL-KDD is historical/reference data         |
| `apache2`          | Apache web-server denial-of-service attack        | Exclude                                               |
| `back`             | Back denial-of-service attack                     | Exclude                                               |
| `buffer_overflow`  | Buffer-overflow attack                            | Exclude                                               |
| `ftp_write`        | Unauthorized FTP file-write activity              | Exclude                                               |
| `guess_passwd`     | Password guessing; protocol unspecified           | Exclude; this label does not identify SSH brute force |
| `httptunnel`       | Tunneling through HTTP                            | Exclude                                               |
| `imap`             | IMAP-related remote-to-local attack               | Exclude                                               |
| `ipsweep`          | Host-sweeping reconnaissance                      | Exclude; not specifically a port scan                 |
| `land`             | Land denial-of-service attack                     | Exclude                                               |
| `loadmodule`       | Load-module user-to-root attack                   | Exclude                                               |
| `mailbomb`         | Mailbomb denial-of-service attack                 | Exclude                                               |
| `mscan`            | Vulnerability-scanning activity                   | Exclude                                               |
| `multihop`         | Multi-hop remote-to-local attack                  | Exclude                                               |
| `named`            | Attack involving the `named` service              | Exclude                                               |
| `neptune`          | Neptune denial-of-service attack                  | Exclude                                               |
| `nmap`             | Nmap scanning activity                            | Exclude; historical/reference dataset                 |
| `perl`             | Perl-related user-to-root attack                  | Exclude                                               |
| `phf`              | PHF web-server attack                             | Exclude                                               |
| `pod`              | Ping-of-death denial-of-service attack            | Exclude                                               |
| `portsweep`        | Port-scanning activity                            | Exclude; historical/reference dataset                 |
| `processtable`     | Process-table exhaustion denial-of-service attack | Exclude                                               |
| `ps`               | Process-status user-to-root attack                | Exclude                                               |
| `rootkit`          | Rootkit-related user-to-root attack               | Exclude                                               |
| `saint`            | SAINT scanning activity                           | Exclude                                               |
| `satan`            | SATAN probing/scanning activity                   | Exclude; historical/reference dataset                 |
| `sendmail`         | Sendmail-related remote-to-local attack           | Exclude                                               |
| `smurf`            | Smurf denial-of-service attack                    | Exclude                                               |
| `snmpgetattack`    | SNMP GET-related attack                           | Exclude                                               |
| `snmpguess`        | SNMP community-string guessing                    | Exclude                                               |
| `spy`              | Spy remote-to-local attack                        | Exclude                                               |
| `sqlattack`        | SQL-related attack                                | Exclude                                               |
| `teardrop`         | Teardrop denial-of-service attack                 | Exclude                                               |
| `udpstorm`         | UDP-flood denial-of-service attack                | Exclude                                               |
| `warezclient`      | Unauthorized software-download activity           | Exclude                                               |
| `warezmaster`      | Unauthorized software-distribution activity       | Exclude                                               |
| `worm`             | Worm-related activity                             | Exclude                                               |
| `xlock`            | Xlock-related remote-to-local attack              | Exclude                                               |
| `xsnoop`           | X-snoop remote-to-local attack                    | Exclude                                               |
| `xterm`            | Xterm-related user-to-root attack                 | Exclude                                               |

- **Benign label:** `normal`
- **Port-scan-related labels:** `portsweep`, `nmap`, and `satan`; `ipsweep` refers to host sweeping rather than specifically port scanning.
- **SSH brute-force label:** No explicit SSH brute-force label.
- **Ambiguous label:** `guess_passwd` indicates password guessing but does not identify the protocol.
- **Excluded labels:** All NSL-KDD labels are excluded from the first experiment because this dataset is retained for historical/reference comparison.

## Term 1 Label Mapping Summary

| ACID label       | Exact source label | Dataset    | Decision |
| ---------------- | ------------------ | ---------- | -------- |
| `benign`         | `BENIGN`           | CICIDS2017 | Include  |
| `port_scan`      | `PortScan`         | CICIDS2017 | Include  |
| `ssh_bruteforce` | `SSH-Patator`      | CICIDS2017 | Include  |
