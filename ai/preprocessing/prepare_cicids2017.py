from preprocessing_fun import preprocessing_fun
import argparse
from pathlib import Path
parser = argparse.ArgumentParser(description="Prepare CICIDS2017")
parser.add_argument("--input", type=Path, required=True, help="folder with raw CSV files")
parser.add_argument("--output", type=Path, required=True, help="folder for processed data")
args = parser.parse_args()
csv_files = sorted(args.input.glob("*.csv"))
if not csv_files:
    raise SystemExit(f"No CSV files found in {args.input}")
args.output.mkdir(parents=True, exist_ok=True)
print(f"Found {len(csv_files)} files")
preprocessing_fun(csv_files, args.output)
print(f"Saving to {args.output}")