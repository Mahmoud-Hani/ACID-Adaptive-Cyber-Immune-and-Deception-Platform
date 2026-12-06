# Term 2 ML & Memory Boundary

## 1. Objective
This document defines the boundaries for the future Machine Learning (ML) and Cyber Immune Memory features planned for Term 2. In Term 1, we are only preparing the skeleton and contracts. No actual model training will occur.

## 2. ML Feature Engineering (Inputs)
The ML model will consume specific features from the `Event v1` contract. Based on the dataset research (CICIDS2017), the following features will be extracted:
- `protocol` (e.g., TCP, UDP)
- `source_port`
- `destination_port`
- `flow_duration`
- `total_forward_packets`
- `total_backward_packets`
- `flow_bytes_per_second`

## 3. ML Output (Response Contract)
When the Backend calls the ML service (`POST /predict`), the model will return a JSON object:
```json
{
  "ml_risk_score": 0.85,
  "is_anomaly": true,
  "reason": "Mock prediction for pipeline testing"
}
