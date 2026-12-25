from scan_consumer import PermanentError, ScanConsumer, ScanRequest, TransientError


def test_duplicate_message_is_scanned_once():
    calls = []

    def fake_scan(msg):
        calls.append(msg)

    scan_request = ScanRequest("payments", "abc123", "sast", "v1")
    consumer = ScanConsumer(fake_scan)

    consumer.process([scan_request, scan_request])

    assert scan_request in consumer.completed
    assert len(calls) == 1


def test_repeated_transient_error_goes_to_dlq():
    calls = []

    def fake_scan(msg):
        calls.append(msg)

        raise TransientError()

    scan_request = ScanRequest("payments", "abc123", "sast", "v1")
    consumer = ScanConsumer(fake_scan)

    consumer.process([scan_request])

    assert consumer.dead_letters == [scan_request]
    assert len(calls) == 3


def test_transient_errors_then_success_completes():
    calls = []

    def fake_scan(msg):
        calls.append(msg)

        if len(calls) != 3:
            raise TransientError()

    scan_request = ScanRequest("payments", "abc123", "sast", "v1")
    consumer = ScanConsumer(fake_scan)

    consumer.process([scan_request])

    assert scan_request in consumer.completed
    assert len(calls) == 3


def test_duplicate_messages_share_retry_limit():
    calls = []

    def fake_scan(msg):
        calls.append(msg)

        raise TransientError()

    scan_request = ScanRequest("payments", "abc123", "sast", "v1")
    consumer = ScanConsumer(fake_scan)

    consumer.process([scan_request, scan_request])

    assert consumer.dead_letters == [scan_request]
    assert len(calls) == 3


def test_permanent_error_goes_to_dlq_without_retry():
    calls = []

    def fake_scan(msg):
        calls.append(msg)

        raise PermanentError()

    scan_request = ScanRequest("payments", "abc123", "sast", "v1")
    consumer = ScanConsumer(fake_scan)

    consumer.process([scan_request, scan_request])

    assert consumer.dead_letters == [scan_request]
    assert len(calls) == 1


def test_unknown_error_does_not_stop_other_messages():
    calls = []

    def fake_scan(msg):
        calls.append(msg)

        if len(calls) == 1:
            raise Exception()

    scan_request = ScanRequest("payments", "abc123", "sast", "v1")
    scan_request_2 = ScanRequest("payments2", "abc1232", "sast2", "v12")
    consumer = ScanConsumer(fake_scan)

    consumer.process([scan_request, scan_request_2])

    assert consumer.dead_letters == [scan_request]
    assert scan_request_2 in consumer.completed
    assert len(calls) == 2
