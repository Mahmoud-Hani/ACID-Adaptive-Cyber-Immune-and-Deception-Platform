# Initial Feature Selection

## Dataset and target

This feature selection uses the CICIDS2017 columns supplied for the dataset. The prediction target is `label`, normalized according to `label-mapping.md`. The columns `label`, `major_cat`, `sub_attack`, and `binary_cat` are target or label-related fields and are excluded from model inputs.

## Mapping the requested feature names to dataset columns

| Requested feature         | CICIDS2017 column                       | Match                                                                |
| ------------------------- | --------------------------------------- | -------------------------------------------------------------------- |
| `protocol`                | Not present in the supplied column list | Unavailable                                                          |
| `source_port`             | Not present in the supplied column list | Unavailable                                                          |
| `destination_port`        | `destination_port`                      | Exact                                                                |
| `flow_duration`           | `flow_duration`                         | Exact                                                                |
| `total_forward_packets`   | `total_fwd_packets`                     | Same forward packet-count feature; dataset uses the abbreviated name |
| `total_backward_packets`  | `total_backward_packets`                | Exact                                                                |
| `flow_bytes_per_second`   | `flow_bytes/s`                          | Same flow byte-rate feature; dataset uses `/s` spelling              |
| `flow_packets_per_second` | `flow_packets/s`                        | Same flow packet-rate feature; dataset uses `/s` spelling            |
| `source_ip`               | Not present in the supplied column list | Unavailable; IP identifiers are excluded from model inputs           |
| `destination_ip`          | Not present in the supplied column list | Unavailable; IP identifiers are excluded from model inputs           |

## Selected input features

| CICIDS2017 column        | Type         | Reason for selection                                                 |
| ------------------------ | ------------ | -------------------------------------------------------------------- |
| `destination_port`       | Integer      | Represents the destination service or port targeted by a connection. |
| `flow_duration`          | Numeric      | Measures how long the flow lasted.                                   |
| `total_fwd_packets`      | Integer      | Counts packets in the forward direction.                             |
| `total_backward_packets` | Integer      | Counts packets in the backward direction.                            |
| `flow_bytes/s`           | Numeric rate | Measures the flow’s byte rate.                                       |
| `flow_packets/s`         | Numeric rate | Measures the flow’s packet rate.                                     |

The selected features are the requested features that are available in the supplied column list. `protocol`, `source_port`, `source_ip`, and `destination_ip` are not included because their columns are not present in that list.

## Other excluded columns

The following available flow columns are excluded from this initial feature set to keep it small and explainable:

- Packet lengths and byte totals: `total_length_of_fwd_packets`, `total_length_of_bwd_packets`, `fwd_packet_length_max`, `fwd_packet_length_min`, `fwd_packet_length_mean`, `fwd_packet_length_std`, `bwd_packet_length_max`, `bwd_packet_length_min`, `bwd_packet_length_mean`, `bwd_packet_length_std`, `min_packet_length`, `max_packet_length`, `packet_length_mean`, `packet_length_std`, `packet_length_variance`, `average_packet_size`, `avg_fwd_segment_size`, `avg_bwd_segment_size`, `subflow_fwd_bytes`, and `subflow_bwd_bytes`.
- Additional timing features: `flow_iat_mean`, `flow_iat_std`, `flow_iat_max`, `flow_iat_min`, `fwd_iat_total`, `fwd_iat_mean`, `fwd_iat_std`, `fwd_iat_max`, `fwd_iat_min`, `bwd_iat_total`, `bwd_iat_mean`, `bwd_iat_std`, `bwd_iat_max`, `bwd_iat_min`, `active_mean`, `active_std`, `active_max`, `active_min`, `idle_mean`, `idle_std`, `idle_max`, and `idle_min`.
- Directional rates and flags: `fwd_packets/s`, `bwd_packets/s`, `fwd_psh_flags`, `bwd_psh_flags`, `fwd_urg_flags`, `bwd_urg_flags`, `fin_flag_count`, `syn_flag_count`, `rst_flag_count`, `psh_flag_count`, `ack_flag_count`, `urg_flag_count`, `cwe_flag_count`, and `ece_flag_count`.
- Other flow fields: `fwd_header_length`, `bwd_header_length`, `fwd_header_length.1`, `down/up_ratio`, `subflow_fwd_packets`, `subflow_bwd_packets`, `init_win_bytes_forward`, `init_win_bytes_backward`, `act_data_pkt_fwd`, and `min_seg_size_forward`.
- Target and label fields: `label`, `major_cat`, `sub_attack`, and `binary_cat`.

## Encoding and numeric handling

- Treat selected fields as numeric inputs. Parse `flow_bytes/s` and `flow_packets/s` as numeric rates.
- Keep `destination_port` as an integer port identifier for the initial tree-based baseline.
- Convert positive or negative infinity in numeric features to missing values.
- Drop rows with missing or unsupported `label` values; do not impute labels.
- Learn any scaling parameters from training data only. Tree-based models do not require feature scaling.

## Data leakage controls

Use only the six selected columns as model inputs. Keep `label`, `major_cat`, `sub_attack`, `binary_cat`, identifiers, and any dataset bookkeeping fields out of the input matrix.
