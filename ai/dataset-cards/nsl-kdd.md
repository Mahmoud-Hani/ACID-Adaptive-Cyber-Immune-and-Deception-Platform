# Source

[Canadian Institute for Cybersecurity](https://www.unb.ca/cic/datasets/nsl.html)

# Related Research

Abbas et al. (2023) reported 99% overall accuracy for their hybrid ensemble model on NSL-KDD. Huang et al. (2024) evaluated their SABPIO feature-selection method on NSL-KDD and reported 90.6% accuracy (±0.7%), 91.5% precision (±0.6%), and F1-scores of 0.887 with a Decision Tree and 0.904 with a Random Forest.

The reported accuracy differs between studies. Since their methods and experimental setups differ, the results should not be treated as a direct comparison or as evidence of ACID’s performance. NSL-KDD serves as a historical benchmark in ACID’s dataset research.

**References**

- Abbas, Q., Hina, S., Sajjad, H., Zaidi, K. S., & Akbar, R. (2023). Optimization of predictive performance of intrusion detection system using hybrid ensemble model for secure systems. _PeerJ Computer Science, 9_, e1552. https://doi.org/10.7717/peerj-cs.1552
- Huang, W., Tian, H., Wang, S., Zhang, C., & Zhang, X. (2024). Integration of simulated annealing into pigeon inspired optimizer algorithm for feature selection in network intrusion detection systems. _PeerJ Computer Science, 10_, e2176. https://doi.org/10.7717/peerj-cs.2176

# License and Redistribution Notes

The official dataset page permits redistribution, republication, and mirroring in any form. Any use or redistribution must cite the NSL-KDD dataset and the research paper specified on the official page.

# Access Date

The dataset was accessed or downloaded on **August 22, 2026**.

# Files Selected for the Experiment

- `kdd_training.csv`
- `kdd_test.csv`

# File Source

Downloaded from the official dataset source.

# Preprocessing Applied by the Publisher

NSL-KDD was created from KDD’99 to reduce redundancy. The publisher removed duplicate records from the training and test sets and selected records by difficulty level to make the dataset more practical for evaluation. The dataset is provided in predefined training and testing files. The dataset documentation does not indicate that the records were normalized or one-hot encoded.

# Dataset Limitations and Representativeness

NSL-KDD is derived from the older KDD’99 benchmark. Although redundant records were removed to support more consistent comparisons, the dataset creators caution that it may not represent existing networks well. It contains prepared connection records rather than raw packet captures. Use it mainly for historical comparison, not as evidence of detection performance on modern traffic or ACID’s lab scenarios.
