import json
from pathlib import Path


def is_xml_item(item: dict) -> bool:
    name = (item.get('name') or '').lower()
    if 'xml format' in name:
        return True
    req = item.get('request') or {}
    headers = req.get('header') or []
    for h in headers:
        key = (h.get('key') or '').lower()
        val = (h.get('value') or '').lower()
        if key == 'accept' and 'application/xml' in val:
            return True
    return False


def ensure_test_event(item: dict) -> dict:
    events = item.setdefault('event', [])
    for ev in events:
        if ev.get('listen') == 'test' and isinstance(ev.get('script', {}).get('exec'), list):
            return ev
    # Create a test event if none exists
    ev = {
        'listen': 'test',
        'script': {
            'type': 'text/javascript',
            'exec': []
        }
    }
    events.append(ev)
    return ev


def prepend_format_tests(item: dict):
    ev = ensure_test_event(item)
    exec_lines = ev['script']['exec']

    # Avoid duplicate insertion
    if any(isinstance(line, str) and 'Format: ' in line for line in exec_lines):
        return

    xml = is_xml_item(item)

    lines = []
    lines.append("// Format checks added automatically")
    lines.append(
        "pm.test('Format: Content-Type header present', function () { pm.expect(pm.response.headers.has(\"Content-Type\")).to.be.true; });"
    )
    if xml:
        lines.append(
            "pm.test('Format: XML Content-Type when applicable', function () { pm.expect(pm.response.headers.get(\"Content-Type\")).to.include('application/xml'); });"
        )
    else:
        lines.append(
            "pm.test('Format: Body is JSON or empty for 204', function () { if (pm.response.code === 204) { pm.expect(pm.response.text()).to.be.empty; } else { pm.expect(() => pm.response.json()).to.not.throw(); } });"
        )
        lines.append(
            "pm.test('Format: JSON Content-Type when applicable', function () { if (pm.response.code !== 204) { pm.expect(pm.response.headers.get(\"Content-Type\")).to.include('application/json'); } });"
        )

    # Prepend new lines before existing tests
    ev['script']['exec'] = lines + exec_lines


def walk_items(items):
    for it in items:
        if 'item' in it:
            walk_items(it['item'])
        else:
            # Only operate on actual requests that have a request object
            if it.get('request'):
                prepend_format_tests(it)


def main():
    path = Path('postmanscipt.json')
    data = json.loads(path.read_text(encoding='utf-8'))
    walk_items(data.get('item', []))
    path.write_text(json.dumps(data, ensure_ascii=False, indent=2), encoding='utf-8')
    print('Updated format tests in postmanscipt.json')


if __name__ == '__main__':
    main()

