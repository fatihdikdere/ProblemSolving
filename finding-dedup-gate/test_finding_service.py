from dataclasses import replace

from finding_service import Finding, FindingService, Severity

findings = [
    Finding(
        "payments",
        "PaymentRepo.cs",
        "GetById",
        "CWE-89",
        "db.Query(sql + id);",
        42,
        Severity.HIGH,
        "CodeQL",
    ),
    Finding(
        "payments",
        "PaymentRepo.cs",
        "GetById",
        "CWE-89",
        "db.Query(sql  +  id); ",
        42,
        Severity.CRITICAL,
        "Fortify",
    ),
    Finding(
        "payments",
        "UserView.cs",
        "Render",
        "CWE-79",
        "Html.Raw(name)",
        10,
        Severity.MEDIUM,
        "Semgrep",
    ),
]
base = Finding(
    "payments",
    "PaymentRepo.cs",
    "GetById",
    "CWE-89",
    "db.Query(sql + id);",
    42,
    Severity.HIGH,
    "CodeQL",
)


def test_shifted_code_is_not_new():
    shifted = replace(base, line=52)
    assert FindingService.should_block([shifted], [base]) is False


def test_new_high_blocks():
    assert FindingService.should_block([base], []) is True


def test_new_medium_does_not_block():
    medium = replace(base, severity=Severity.MEDIUM)
    assert FindingService.should_block([medium], []) is False


def test_merge():
    result = FindingService.merge(findings)

    assert len(result) == 2
    assert result[0].severity == Severity.CRITICAL
    assert set(result[0].tools) == {"CodeQL", "Fortify"}


def test_medium_to_high_blocks():
    medium = replace(base, severity=Severity.MEDIUM)
    assert FindingService.should_block([base], [medium]) is True


def test_high_to_critical_does_not_block():
    critical = replace(base, severity=Severity.CRITICAL)
    assert FindingService.should_block([critical], [base]) is False
