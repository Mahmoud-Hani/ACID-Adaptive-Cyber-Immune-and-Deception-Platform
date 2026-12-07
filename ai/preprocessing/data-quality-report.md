# CICIDS2017 Data Quality Report

## Dataset summary

| Item                                             | Result                                      |
| ------------------------------------------------ | ------------------------------------------- |
| Input file                                       | `cicids.csv`                                |
| Rows at the start of the reported quality checks | 2,827,817, after the negative-value filters |
| Columns at that point                            | 76                                          |

## Cleaning and quality results

| Check or action                              | Observed result                                                     |
| -------------------------------------------- | ------------------------------------------------------------------- |
| Negative `flow_duration`                     | 115 rows found and removed                                          |
| Negative `flow_iat_min`                      | 2,776 rows found and removed                                        |
| Negative `fwd_header_length`                 | 35 rows found and removed                                           |
| Negative `bwd_header_length`                 | None found                                                          |
| Missing values                               | 1,357 in `flow_bytes/s`; 1,357 rows removed with `dropna()`         |
| Duplicate rows                               | 307,366 found after missing-row removal and removed                 |
| Rows after missing-row and duplicate removal | 2,519,094                                                           |
| Infinite numeric values                      | 2,422 cells: 1,211 in `flow_bytes/s` and 1,211 in `flow_packets/s`  |
| Infinite rates and zero duration             | All 1,211 infinite-rate rows had `flow_duration == 0`               |
| Constant column                              | `bwd_psh_flags` had one unique value                                |
| IP columns                                   | No IP address columns are included in the processed feature columns |

The 2,519,094 rows are not all clean training rows. Infinite rate values were later changed to missing values. `flow_bytes/s` was then dropped, but the resulting missing values in `flow_packets/s` were not removed or imputed before model training.

The negative-value counts were measured in sequence, so they may overlap and should not be added to calculate a total rejected-row count.

## Source label distribution

The following counts were recorded before negative-value, missing-value, and duplicate cleanup:

| Label                      |      Rows |
| -------------------------- | --------: |
| `benign`                   | 2,273,097 |
| `dos hulk`                 |   231,073 |
| `portscan`                 |   158,930 |
| `ddos`                     |   128,027 |
| `dos goldeneye`            |    10,293 |
| `ftp-patator`              |     7,938 |
| `ssh-patator`              |     5,897 |
| `dos slowloris`            |     5,796 |
| `dos slowhttptest`         |     5,499 |
| `bot`                      |     1,966 |
| `web attack-brute force`   |     1,507 |
| `web attack-xss`           |       652 |
| `infiltration`             |        36 |
| `web attack-sql injection` |        21 |
| `heartbleed`               |        11 |

All 15 labels listed above received a `major_cat` value. The mapping function has no fallback for unknown labels, so an unrecognized label would produce a missing category rather than a clear validation error.

## Features used for model training

A reduced feature list was not applied in the model pipeline. The input matrix was built by excluding `label`, `major_cat`, `sub_attack`, and `binary_cat`; `flow_bytes/s` had also been removed from the data before model training. The remaining feature columns were used as inputs.

The preprocessing also removed these bulk fields: `bwd_avg_packets/bulk`, `fwd_avg_packets/bulk`, `bwd_avg_bytes/bulk`, `fwd_avg_bytes/bulk`, `fwd_avg_bulk_rate`, and `bwd_avg_bulk_rate`.

## ACID validation requirements

- Reject empty files and empty dataframes.
- Report missing and unexpected columns, duplicate column names, and wrong feature data types.
- Reject invalid source labels; report missing values, duplicate rows, and infinite values with rows loaded, accepted, and rejected.
- Validate IP address formatting if IP columns are added.
- Allow only `benign`, `port_scan`, and `ssh_bruteforce` as ACID `detection_type` values for the initial scenarios.
- Allow `T1046` and `T1110.001` for the initial MITRE mappings; reject invalid IDs such as `T9999`.
- Include class distribution, selected and excluded features, and warnings in the quality report.
