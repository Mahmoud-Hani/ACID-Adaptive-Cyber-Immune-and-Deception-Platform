import json
from pathlib import Path

import pytest
from jsonschema import Draft202012Validator, FormatChecker
from jsonschema.exceptions import ValidationError


ROOT = Path(__file__).resolve().parents[2]
# FIXED: Pointing to the actual source of truth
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


# -------------------------
# Valid test payloads
# -------------------------

VALID_EVENT = {
    "event_id": "evt_1234567890abcdef1234567890abcdef",
    "timestamp": "2026-11-24T10:30:00Z",
    "event_type": "network_connection",
    "source": "zeek",
    "src_ip": "10.10.10.20",
    "dst_ip": "10.10.10.30",
    "src_port": 52344,
    "dst_port": 22,
    "protocol": "tcp",
    "raw_data": {},
}

# FIXED: Added rule_version, metric, and evidence_event_ids. Removed techniques (moved to Incident).
VALID_DETECTION = {
    "detection_id": "det_1234567890abcdef1234567890abcdef",
    "event_id": "evt_1234567890abcdef1234567890abcdef",
    "detection_type": "ssh_bruteforce",
    "severity": "high",
    "confidence": 0.95,
    "description": "Multiple failed SSH authentication attempts",
    "timestamp": "2026-11-24T10:35:00Z",
    "rule_version": "ssh_bruteforce-0.1",
    "metric": "failed_auth_attempts",
    "evidence_event_ids": ["evt_1234567890abcdef1234567890abcdef"]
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
    "detection_ids": ["det_1234567890abcdef1234567890abcdef"],
    "evidence": [
        {
            "event_id": "evt_1234567890abcdef1234567890abcdef",
            "raw_ref": "zeek://ssh.log#line-101",
            "pcap_reference": "scan_02.pcap"
        }
    ],
    "timeline": [
        {
            "timestamp": "2026-11-24T10:35:00Z",
            "entry_type": "detection",
            "ref_id": "det_1234567890abcdef1234567890abcdef",
            "description": "SSH brute force detection triggered."
        }
    ],
    "techniques": [
        {
            "technique_id": "T1110.001",
            "technique_name": "Password Guessing",
            "tactic_id": "TA0006",
            "tactic_name": "Credential Access",
            "confidence": "high",
            "reason": "Evidence of repeated failed logins.",
            "evidence_event_ids": ["evt_1234567890abcdef1234567890abcdef"],
            "validation_status": "pending_analyst_validation"
        }
    ],
    "attack_version": "v15.1",
    "cti": {
        "status": "hit",
        "enrichment_id": "enr_1234567890abcdef1234567890abcdef",
        "source": "offline-fixture",
        "tags": ["scanner", "suspicious"],
        "confidence": 0.85,
        "fetched_at": "2026-11-24T10:35:00Z"
    }
}


# -------------------------
# Tests
# -------------------------

def test_valid_event():
    validate_payload("event", VALID_EVENT)

def test_event_missing_required_field():
    payload = VALID_EVENT.copy()
    payload.pop("event_id")
    with pytest.raises(ValidationError):
        validate_payload("event", payload)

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
    validate_payload("detection", payload)

def test_valid_incident():
    validate_payload("incident", VALID_INCIDENT)

def test_incident_missing_required_field():
    payload = VALID_INCIDENT.copy()
    payload.pop("incident_id")
    with pytest.raises(ValidationError):
        validate_payload("incident", payload)

def test_valid_mitre_technique():
    payload = VALID_INCIDENT.copy()
    payload["techniques"] = [
        {
            "technique_id": "T1046",
            "technique_name": "Network Service Discovery",
            "tactic_id": "TA0007",
            "tactic_name": "Discovery",
            "confidence": "high",
            "reason": "Network scan detected.",
            "evidence_event_ids": ["evt_1234567890abcdef1234567890abcdef"],
            "validation_status": "approved"
        }
    ]
    validate_payload("incident", payload)

def test_invalid_mitre_technique():
    payload = VALID_INCIDENT.copy()
    payload["techniques"] = [
        {
            "technique_id": "T9999", # Invalid ID
            "technique_name": "Fake",
            "tactic_id": "TA0006",
            "tactic_name": "Credential Access",
            "confidence": "high",
            "reason": "Fake.",
            "evidence_event_ids": ["evt_1234567890abcdef1234567890abcdef"],
            "validation_status": "approved"
        }
    ]
    with pytest.raises(ValidationError):
        validate_payload("incident", payload)
