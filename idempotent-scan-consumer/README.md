# Idempotent Scan Consumer

Processes security-scan requests from a queue, retrying transient failures up
to a limit and routing anything that cannot complete to a dead-letter list,
without scanning a duplicate or already-completed request twice.

## How it works

- **Dedup:** a request already in `completed` or `dead_letters` is skipped.
- **Retry:** `TransientError` is retried up to `max_attempts` times (shared
  across duplicate messages), then the request goes to `dead_letters`.
- **No retry:** `PermanentError` and any other exception go straight to
  `dead_letters`.

## Run the tests

Requires Python 3.9+.

```bash
pip install pytest
pytest -v
```
