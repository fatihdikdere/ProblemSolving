# Finding Deduplication & CI Gate

Merges duplicate security findings from multiple scanners (e.g. CodeQL, Fortify,
Semgrep) and blocks a pull request only on new High/Critical findings.

## How it works

- **Fingerprint:** repo + file + method + CWE + normalized code. Line numbers are
  excluded, so a finding stays the same when code moves.
- **Merge:** findings with the same fingerprint become one record with the highest
  severity and the list of tools that reported it.
- **Gate:** `should_block` compares the PR findings with the baseline.

| PR finding    | Baseline      | Result |
| ------------- | ------------- | ------ |
| Low/Medium    | any           | pass   |
| High/Critical | not present   | block  |
| High/Critical | Low/Medium    | block  |
| High/Critical | High/Critical | pass   |

## Complexity

O(n + m) time and space, where n = PR findings and m = baseline findings.

## Known limitations

- Identical code repeated in the same method shares one fingerprint, so a new
  copy of a baselined finding is not detected.
- Renaming a file or method changes the fingerprint, so old findings look new.
- Whitespace inside string literals is also ignored.

## Run the tests

Requires Python 3.9+.

```bash
pip install pytest
pytest -v
```
