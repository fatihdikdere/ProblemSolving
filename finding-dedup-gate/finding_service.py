from collections.abc import Iterable
from dataclasses import dataclass
from enum import IntEnum, auto


class Severity(IntEnum):
    LOW = auto()
    MEDIUM = auto()
    HIGH = auto()
    CRITICAL = auto()


@dataclass(frozen=True)
class Finding:
    repo: str
    file: str
    method: str
    cwe: str
    code: str
    line: int
    severity: Severity
    tool: str


@dataclass(frozen=True)
class MergedFinding:
    key: str
    severity: Severity
    tools: list[str]


class FindingService:
    @staticmethod
    def normalize(code: str) -> str:
        return "".join(code.split())

    @staticmethod
    def build_key(f: Finding) -> str:
        key = f"{f.repo}:{f.file}:{f.method}:{f.cwe}:{FindingService.normalize(f.code)}"

        return key

    @staticmethod
    def merge(findings: Iterable[Finding]) -> list[MergedFinding]:
        merged_findings: dict[str, MergedFinding] = {}

        for f in findings:
            key = FindingService.build_key(f)

            if key not in merged_findings:
                merged_finding = MergedFinding(key, f.severity, [f.tool])
                merged_findings[key] = merged_finding
            else:
                merged_finding_in_dict = merged_findings[key]
                severity = max(merged_finding_in_dict.severity, f.severity)
                tools = (
                    merged_finding_in_dict.tools
                    if f.tool in merged_finding_in_dict.tools
                    else merged_finding_in_dict.tools + [f.tool]
                )
                merged_finding_new = MergedFinding(key, severity, tools)

                merged_findings[key] = merged_finding_new

        return list(merged_findings.values())

    @staticmethod
    def should_block(
        pr_findings: Iterable[Finding], baseline: Iterable[Finding]
    ) -> bool:
        pr_findings_merged = FindingService.merge(pr_findings)
        baseline_merged = FindingService.merge(baseline)
        baseline_by_key = {b.key: b.severity for b in baseline_merged}

        for pr_finding in pr_findings_merged:
            if pr_finding.severity not in (Severity.HIGH, Severity.CRITICAL):
                continue

            baseline_severity = baseline_by_key.get(pr_finding.key)

            if baseline_severity is None:
                return True

            if baseline_severity not in (Severity.HIGH, Severity.CRITICAL):
                return True

        return False
