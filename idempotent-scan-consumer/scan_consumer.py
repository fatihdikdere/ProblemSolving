from collections import deque
from collections.abc import Callable, Iterable
from dataclasses import dataclass


class TransientError(Exception):
    pass


class PermanentError(Exception):
    pass


@dataclass(frozen=True)
class ScanRequest:
    repo: str
    commit_sha: str
    scan_type: str
    ruleset_version: str


class ScanConsumer:
    def __init__(
        self, scan: Callable[[ScanRequest], None], max_attempts: int = 3
    ) -> None:
        self.completed: set[ScanRequest] = set()
        self.dead_letters: list[ScanRequest] = []
        self.scan = scan
        self.max_attempts = max_attempts
        self.attempts: dict[ScanRequest, int] = {}

    def process(self, messages: Iterable[ScanRequest]) -> None:
        pending = deque(messages)

        while pending:
            message = pending.popleft()

            if message in self.completed or message in self.dead_letters:
                continue

            try:
                self.scan(message)
                self.completed.add(message)
            except TransientError:
                attempts = self.attempts.get(message, 0) + 1

                if attempts < self.max_attempts:
                    pending.append(message)
                    self.attempts[message] = attempts
                else:
                    self.dead_letters.append(message)
            except PermanentError:
                self.dead_letters.append(message)
            except Exception:
                self.dead_letters.append(message)
