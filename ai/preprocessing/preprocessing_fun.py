import pandas as pd
import numpy as np
from pathlib import Path
import shutil
import json
from sklearn.model_selection import train_test_split

def preprocessing_fun(csv_files, output_path):
    datasets = []
    for file in csv_files:
        dataset = pd.read_csv(file, low_memory=False)
        datasets.append(dataset)
    cicids = pd.concat(datasets, ignore_index=True)

    cicids.columns = cicids.columns.str.strip()
    cicids.columns = cicids.columns.str.replace(' ', '_')
    cicids.columns = cicids.columns.str.lower()

    cicids['label'] = cicids['label'].str.strip()
    cicids['label'] = cicids['label'].str.lower()
    cicids['label'] = cicids['label'].str.replace(' � ', '-')

    clean_cicids = cicids.copy()
    null_counts = clean_cicids.isna().sum().sum()
    clean_cicids = clean_cicids.dropna()


    duplicate_counts = clean_cicids.duplicated().sum()
    clean_cicids = clean_cicids.drop_duplicates()

    numerical_feature = clean_cicids.select_dtypes(include = 'number').columns
    mask = (~clean_cicids[numerical_feature].isin([np.inf, -np.inf])).all(axis = 1)
    clean_cicids = clean_cicids.loc[mask].copy()

    allowed_negative_cols = ["init_win_bytes_forward", "init_win_bytes_backward"]
    num_cols = clean_cicids.select_dtypes(include="number").columns
    cols_to_check = [c for c in num_cols if c not in allowed_negative_cols]
    mask = (clean_cicids[cols_to_check] >= 0).all(axis=1)
    clean_cicids = clean_cicids.loc[mask].copy()

    unwanted_features  = ['bwd_avg_packets/bulk','fwd_avg_packets/bulk','bwd_avg_bytes/bulk',
            'fwd_avg_bytes/bulk', 'fwd_avg_bulk_rate', 'bwd_avg_bulk_rate']
    clean_cicids = clean_cicids.drop(columns=unwanted_features)

    label_mapping = {
        'benign' : 'benign',
        'portscan' : 'port_scan',
        'ssh-patator' : 'ssh_bruteforce'
    }
    clean_cicids['label'] = clean_cicids['label'].replace(label_mapping)

    clean_cicids = clean_cicids[clean_cicids['label'].isin(['benign', 'port_scan', 'ssh_bruteforce'])]

    train, test = train_test_split(
        clean_cicids,
        test_size=0.30,
        random_state=42,
        stratify=clean_cicids["label"],
    )

    train.to_csv(f"{output_path}/train.csv", index= False)
    test.to_csv(f"{output_path}/test.csv", index= False)

    mapping_source =  Path(__file__).resolve().parent.parent / "fixtures" / "label-mapping.json"
    shutil.copy(mapping_source, f"{output_path}/label-map.json")


    excluded_labels = sorted(
        set(cicids["label"].dropna().unique()) - set(label_mapping)
    )

    included_features = [
        col for col in clean_cicids.columns
        if col != "label"
    ]

    excluded_features = [
        col for col in cicids.columns
        if col != "label" and col not in included_features
    ]


    report = {
        'Rows loaded': cicids.shape[0],
        'Rows accepted' : clean_cicids.shape[0],
        'Rows rejected': cicids.shape[0] - clean_cicids.shape[0],
        'Columns rejected' : len(cicids.columns) - len(clean_cicids.columns),
        'Missing values': null_counts,
        'Duplicate rows': duplicate_counts,
        "Included features": included_features,
        "Excluded features": excluded_features,
        'Class distribution': clean_cicids["label"].value_counts().to_dict(),
        'Training ratio' : f"{round(len(train) /(len(train) + len(test)) * 100)} %",
        'Testing ratio' : f"{round(len(test) /(len(train) + len(test)) * 100)} %",
        'Stratification: enabled' : "enabled",
        'Random seed' : 42,
        'Included labels' : clean_cicids["label"].unique().tolist(),
        'Excluded labels' : excluded_labels,
        'Label mapping': label_mapping
    }

    (output_path / "preprocessing-report.json").write_text(json.dumps(report, indent=2, default= lambda value : value.item()), encoding='utf-8') 