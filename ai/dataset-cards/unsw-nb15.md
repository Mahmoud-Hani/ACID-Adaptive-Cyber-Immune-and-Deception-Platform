# Source

[UNSW Research](https://research.unsw.edu.au/projects/unsw-nb15-dataset)

# Related Research

Abbas et al. (2023) reported 98.53% overall accuracy for their hybrid ensemble model on UNSW-NB15. Huang et al. (2024) reported F1-scores of 0.920 with a Decision Tree and 0.927 with a Random Forest. Their feature-selection method retained six features, compared with 43 when using all features.

Schoenborn and Althoff (2022) evaluated a multi-agent case-based reasoning prototype on selected UNSW-NB15 attack categories. Reported true-positive rates varied: Generic 99.4%, Fuzzers 86.1%, Shellcode 37.1%, Backdoor 9.1%, and Worms 0%. Due to computing-resource limits, their evaluation used up to the first 1,000 test cases per category.

The studies use different methods and evaluation setups, so their results are not directly comparable and should not be treated as ACID performance results.

**References**

- Abbas, Q., Hina, S., Sajjad, H., Zaidi, K. S., & Akbar, R. (2023). Optimization of predictive performance of intrusion detection system using hybrid ensemble model for secure systems. _PeerJ Computer Science, 9_, e1552. https://doi.org/10.7717/peerj-cs.1552
- Huang, W., Tian, H., Wang, S., Zhang, C., & Zhang, X. (2024). Integration of simulated annealing into pigeon inspired optimizer algorithm for feature selection in network intrusion detection systems. _PeerJ Computer Science, 10_, e2176. https://doi.org/10.7717/peerj-cs.2176
- Schoenborn, J. M., & Althoff, K.-D. (2022). Multi-Agent Case-Based Reasoning: A Network Intrusion Detection System. _CEUR Workshop Proceedings, 3341_, 258–269.

# License and Redistribution Notes

The official dataset page grants free use for academic research. Commercial use requires agreement with the authors. The page does not specify a standard open license or clearly state general redistribution terms; obtain permission before redistributing the files, particularly for commercial use. Cite the dataset and the publications identified on the official page.

# Access Date

The dataset was accessed or downloaded on **September 9, 2026**.

# Files Selected for the Experiment

- `UNSW_NB15_training-set.csv`
- `UNSW_NB15_testing-set.csv`

# File Source

Downloaded from the official dataset source.

# Preprocessing Applied by the Publisher

The publisher captured network traffic and used Argus and Bro-IDS tools to generate traffic features and labeled records. The data is provided in CSV files, including prepared training and testing sets. The dataset documentation does not indicate that these files were normalized or one-hot encoded.

# Dataset Limitations and Representativeness

UNSW-NB15 combines normal activity with synthetic attack behaviors generated in a cyber range. It represents that test environment and its attack scenarios, not the full variety of operational network traffic. The original dataset is class-imbalanced, with normal traffic accounting for more than 87% of records. Report the class distribution of the specific files used, since results can vary across attack categories.
