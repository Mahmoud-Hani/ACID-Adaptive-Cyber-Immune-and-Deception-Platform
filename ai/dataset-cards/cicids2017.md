# Source

[Canadian Institute for Cybersecurity](https://www.unb.ca/cic/datasets/ids-2017.html)

# Related Research

Huang et al. (2024) evaluated their SABPIO feature-selection method on CIC-IDS-2017 using a 20% sample and 100 repeated experiments with Decision Tree and Random Forest classifiers. They reported 99.44% overall accuracy and F1-scores of 0.996 and 0.998, respectively.

Schoenborn and Althoff (2022) considered CICIDS2017 when selecting a dataset, but used UNSW-NB15 for their evaluation. Abbas et al. (2023) evaluated CSE-CIC-IDS2018, not CICIDS2017. Those two studies therefore provide no CICIDS2017 performance results.

These findings are specific to the authors’ data and experimental setups; they do not demonstrate performance on ACID’s isolated lab traffic.

**References**

- Huang, W., Tian, H., Wang, S., Zhang, C., & Zhang, X. (2024). Integration of simulated annealing into pigeon inspired optimizer algorithm for feature selection in network intrusion detection systems. _PeerJ Computer Science, 10_, e2176. https://doi.org/10.7717/peerj-cs.2176
- Schoenborn, J. M., & Althoff, K.-D. (2022). Multi-Agent Case-Based Reasoning: A Network Intrusion Detection System. _CEUR Workshop Proceedings, 3341_, 258–269.

# License and Redistribution Notes

The official dataset page permits redistribution, republication, and mirroring. Any use or redistribution must cite CICIDS2017 and its associated research paper. The page does not identify a standard license such as Creative Commons, so retain the source’s attribution requirements when using or sharing the files.

# Access Date

The dataset was accessed or downloaded on **August 22, 2026**.

# Files Selected for the Experiment

- `Monday-WorkingHours.pcap_ISCX.csv`
- `Tuesday-WorkingHours.pcap_ISCX.csv`
- `Wednesday-workingHours.pcap_ISCX.csv`
- `Thursday-WorkingHours-Morning-WebAttacks.pcap_ISCX.csv`
- `Thursday-WorkingHours-Afternoon-Infilteration.pcap_ISCX.csv`
- `Friday-WorkingHours-Morning.pcap_ISCX.csv`
- `Friday-WorkingHours-Afternoon-PortScan.pcap_ISCX.csv`
- `Friday-WorkingHours-Afternoon-DDos.pcap_ISCX.csv`

# File Source

Downloaded from the official dataset source.

# Preprocessing Applied by the Publisher

The publisher used CICFlowMeter to extract more than 80 network-flow features from captured traffic and provided labeled flow records as CSV files. Flow labels were assigned using information including timestamps, source and destination IP addresses, ports, and protocol. The publisher also provides PCAP files. The dataset documentation does not indicate that the released files were normalized or encoded.

# Dataset Limitations and Representativeness

CICIDS2017 was collected in a controlled lab over five days in 2017, using attacks generated in that environment. Its traffic may not represent current networks or ACID’s isolated lab, and its attack classes are imbalanced. An independent analysis identified issues with attack simulation, flow construction, feature extraction, and labeling; it reported that more than 25% of flows were artifacts. Interpret results with care, especially for rare attack labels.
