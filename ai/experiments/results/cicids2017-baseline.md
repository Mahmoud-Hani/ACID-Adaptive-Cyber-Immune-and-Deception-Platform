# CICIDS Graduation Project

This notebook trains and evaluates machine-learning classifiers for CICIDS network traffic. It compares models with five-fold cross-validation using macro F1-score, selects the best-performing pipeline, and evaluates it on a held-out test set.

Notebook: `CICIDS_Graduation_Project.ipynb`

## Results

The saved run selected CatBoost, which achieved the highest cross-validation macro F1-score (**0.98797**). Held-out test results:

| Metric   |            Result |
| -------- | ----------------: |
| Accuracy | 0.99905 (99.905%) |

### Classification report

| Class            | Precision | Recall | F1-score | Support |
| ---------------- | --------: | -----: | -------: | ------: |
| 0                |      1.00 |   1.00 |     1.00 | 627,590 |
| 1                |      0.98 |   1.00 |     0.99 |  27,307 |
| 2                |      0.98 |   0.97 |     0.97 |     977 |
| Macro average    |      0.99 |   0.99 |     0.99 | 655,874 |
| Weighted average |      1.00 |   1.00 |     1.00 | 655,874 |

The notebook also plots the held-out test set confusion matrix. Classification report values are rounded to two decimal places.

## Running the notebook

Open `CICIDS_Graduation_Project.ipynb` in Jupyter and run the cells in order.
