import json
from pathlib import Path

import pytest
from jsonschema import Draft202012Validator, FormatChecker
from jsonschema.exceptions import ValidationError


ROOT = Path(__file__).resolve().parents[2]
SCHEMA_DIR = ROOT / "contracts" / "v1"

FORMAT_CHECKER = FormatChecker()


def load_schema(name):
    schema_path = SCHEMA_DIR / f"{name}.schema.json"
    with schema_path.open(encoding="utf-8") as file:
        return json.load(file)


def validate_payload(schema_name, payload):
    schema = load_schema(schema_name)
    validator = Draft202012Validator(schema, format_checker=FORMAT_CHECKER)
    validator.validate(payload)


EVT_ID = "evt_1234567890abcdef1234567890abcdef"
DET_ID = "det_1234567890abcdef1234567890abcdef"

# مطابق لـ contracts/v1/event.schema.json (كل الحقول required و additionalProperties: false)
VALID_EVENT = {
    "event_id": EVT_ID,
    "event_version": "1.0",
    "timestamp": "2026-11-24T10:30:00Z",
    "event_type": "network_connection",
    "source_ip": "10.10.10.20",
    "source_port": 52344,
    "destination_ip": "10.10.10.30",
    "destination_port": 22,
    "protocol": "tcp",
    "icmp_type": None,
    "icmp_code": None,
    "service": None,
    "sensor": "zeek",
    "sensor_id": "zeek-01",
    "duration": 0.5,
    "source_packets": 4,
    "destination_packets": 3,
    "source_bytes": 240,
    "destination_bytes": 180,
    "outcome": None,
    "username": None,
    "raw_ref": "zeek://scan_02/conn.log#line-101",
    "pcap_reference": "scan_02.pcap",
}

# حدث محاولة دخول SSH (هجوم Hydra)
VALID_SSH_AUTH_EVENT = {
    **VALID_EVENT,
    "event_type": "authentication_attempt",
    "service": "ssh",
    "outcome": "failure",
    "username": "root",
    "raw_ref": "zeek://scan_02/ssh.log#line-101",
}

# مطابق لـ contracts/v1/detection.schema.json (additionalProperties: false)
VALID_DETECTION = {
    "detection_id": DET_ID,
    "detection_version": "1.0",
    "detection_type": "ssh_bruteforce",
    "detected_at": "2026-11-24T10:35:00Z",
    "source_ip": "10.10.10.20",
    "destination_ips": ["10.10.10.30"],
    "destination_ports": [22],
    "window_start": "2026-11-24T10:34:00Z",
    "window_end": "2026-11-24T10:35:00Z",
    "metric": "failed_auth_attempts",
    "observed_value": 15,
    "threshold": 10,
    "severity": "high",
    "explanation": "Multiple failed SSH authentication attempts",
    "detector_version": "ssh_bruteforce-0.1",
    "evidence_event_ids": [EVT_ID],
}

SSH_TECHNIQUE = {
    "technique_id": "T1110.001",
    "technique_name": "Password Guessing",
    "tactic_id": "TA0006",
    "tactic_name": "Credential Access",
    "confidence": "high",
    "reason": "Evidence of repeated failed logins.",
    "evidence_event_ids": [EVT_ID],
    "validation_status": "pending_analyst_validation",
}

SCAN_TECHNIQUE = {
    "technique_id": "T1046",
    "technique_name": "Network Service Discovery",
    "tactic_id": "TA0007",
    "tactic_name": "Discovery",
    "confidence": "high",
    "reason": "Network scan detected.",
    "evidence_event_ids": [EVT_ID],
    "validation_status": "approved",
}

VALID_INCIDENT = {
    "incident_id": "inc_1234567890abcdef1234567890abcdef",
    "incident_version": "1.0",
    "title": "SSH Brute Force Activity",
    "detection_types": ["ssh_bruteforce"],
    "status": "new",
    "severity": "high",
    "explanation": "Multiple failed SSH authentication attempts from a single source.",
    "source_ip": "10.10.10.20",
    "target_ips": ["10.10.10.30"],
    "first_seen": "2026-11-24T10:35:00Z",
    "last_seen": "2026-11-24T10:36:00Z",
    "created_at": "2026-11-24T10:37:00Z",
    "updated_at": "2026-11-24T10:37:00Z",
    "detection_ids": [DET_ID],
    "evidence": [
        {
            "event_id": EVT_ID,
            "raw_ref": "zeek://scan_02/ssh.log#line-101",
            "pcap_reference": "scan_02.pcap",
        }
    ],
    "timeline": [
        {
            "timestamp": "2026-11-24T10:35:00Z",
            "entry_type": "detection",
            "ref_id": DET_ID,
            "description": "SSH brute force detection triggered.",
        }
    ],
    "techniques": [SSH_TECHNIQUE],
    "attack_version": "v15.1",
    "cti": {
        "status": "hit",
        "enrichment_id": "enr_1234567890abcdef1234567890abcdef",
        "source": "offline-fixture",
        "tags": ["scanner", "suspicious"],
        "confidence": 0.85,
        "fetched_at": "2026-11-24T10:35:00Z",
    },
}


# ---------- Event ----------

def test_valid_event():
    validate_payload("event", VALID_EVENT)


def test_event_missing_required_field():
    payload = VALID_EVENT.copy()
    payload.pop("event_id")
    with pytest.raises(ValidationError):
        validate_payload("event", payload)


def test_ssh_auth_event_valid():
    validate_payload("event", VALID_SSH_AUTH_EVENT)


def test_ssh_auth_event_requires_outcome():
    payload = VALID_SSH_AUTH_EVENT.copy()
    payload["outcome"] = None
    with pytest.raises(ValidationError):
        validate_payload("event", payload)


def test_old_ssh_auth_event_type_rejected():
    payload = VALID_EVENT.copy()
    payload["event_type"] = "ssh_auth"
    with pytest.raises(ValidationError):
        validate_payload("event", payload)


def test_event_extra_field_rejected():
    payload = VALID_EVENT.copy()
    payload["raw_data"] = {}
    with pytest.raises(ValidationError):
        validate_payload("event", payload)


# ---------- Detection ----------

def test_valid_detection():
    validate_payload("detection", VALID_DETECTION)


def test_detection_missing_required_field():
    payload = VALID_DETECTION.copy()
    payload.pop("detection_id")
    with pytest.raises(ValidationError):
        validate_payload("detection", payload)


def test_ssh_bruteforce_detection_type():
    payload = VALID_DETECTION.copy()
    payload["detection_type"] = "ssh_bruteforce"
    payload["metric"] = "failed_auth_attempts"
    validate_payload("detection", payload)


def test_port_scan_detection_type():
    payload = VALID_DETECTION.copy()
    payload["detection_type"] = "port_scan"
    payload["metric"] = "unique_destination_ports"
    payload["destination_ports"] = [21, 22, 80, 443]
    validate_payload("detection", payload)


def test_detection_type_metric_mismatch_rejected():
    payload = VALID_DETECTION.copy()
    payload["detection_type"] = "port_scan"  # metric فاضل failed_auth_attempts
    with pytest.raises(ValidationError):
        validate_payload("detection", payload)


def test_unknown_detection_type_rejected():
    payload = VALID_DETECTION.copy()
    payload["detection_type"] = "fake_attack"
    with pytest.raises(ValidationError):
        validate_payload("detection", payload)


# ---------- Incident ----------

def test_valid_incident():
    validate_payload("incident", VALID_INCIDENT)


def test_incident_missing_required_field():
    payload = VALID_INCIDENT.copy()
    payload.pop("incident_id")
    with pytest.raises(ValidationError):
        validate_payload("incident", payload)


def test_valid_mitre_technique():
    payload = VALID_INCIDENT.copy()
    payload["techniques"] = [SCAN_TECHNIQUE]
    validate_payload("incident", payload)


def test_ssh_technique_t1110_001_valid():
    payload = VALID_INCIDENT.copy()
    payload["techniques"] = [SSH_TECHNIQUE]
    validate_payload("incident", payload)


def test_invalid_mitre_technique():
    fake = SSH_TECHNIQUE.copy()
    fake["technique_id"] = "T9999"
    fake["technique_name"] = "Fake"
    fake["validation_status"] = "approved"
    payload = VALID_INCIDENT.copy()
    payload["techniques"] = [fake]
    with pytest.raises(ValidationError):
        validate_payload("incident", payload)


def test_multiple_techniques_valid():
    payload = VALID_INCIDENT.copy()
    payload["detection_types"] = ["port_scan", "ssh_bruteforce"]
    payload["techniques"] = [SCAN_TECHNIQUE, SSH_TECHNIQUE]
    validate_payload("incident", payload)
