import json
from pathlib import Path


def lower(s: str) -> str:
    return s.lower() if isinstance(s, str) else s


MODEL_FIELDS = {
    'categories': {
        'single': ['categoryId', 'name', 'description', 'createdDate'],
        'mutable': ['name', 'description']
    },
    'products': {
        'single': ['productId', 'name', 'description', 'price', 'categoryId', 'isActive'],
        'mutable': ['name', 'description', 'price', 'categoryId', 'isActive']
    },
    'payment': {
        'single': ['paymentId', 'orderId', 'amount', 'paymentDate', 'paymentMethod'],
        'mutable': ['orderId', 'amount', 'paymentMethod']
    },
    'orders': {
        'single': ['orderId', 'userId', 'orderDate', 'status', 'paymentId'],
        'mutable': ['userId', 'status', 'paymentId']
    },
    'orderdetails': {
        'single': ['orderDetailId', 'orderId', 'productId', 'quantity', 'unitPrice'],
        'mutable': ['orderId', 'productId', 'quantity', 'unitPrice']
    },
    'auth': {
        'authResponse': ['accessToken', 'refreshToken', 'expires', 'user'],
        'user': ['userId', 'username', 'email', 'firstName', 'lastName', 'createdDate', 'isActive', 'role']
    }
}


def ensure_test_event(item: dict) -> dict:
    events = item.setdefault('event', [])
    for ev in events:
        if ev.get('listen') == 'test' and isinstance(ev.get('script', {}).get('exec'), list):
            return ev
    ev = {
        'listen': 'test',
        'script': {
            'type': 'text/javascript',
            'exec': []
        }
    }
    events.append(ev)
    return ev


def is_select_request(req: dict, item_name: str) -> bool:
    # Skip strict model checks when field selection is used
    if 'Field Selection' in (item_name or ''):
        return True
    query = (req or {}).get('url', {}).get('query') or []
    for q in query:
        if lower(q.get('key')) == 'select' and q.get('value'):
            return True
    return False


def add_lines(ev, lines):
    exec_lines = ev['script']['exec']
    # Avoid duplicates
    if any('Model:' in line for line in exec_lines if isinstance(line, str)):
        return
    ev['script']['exec'] = exec_lines + lines


def build_compare_lines(prefix: str, fields: list, compare_fields: list, extra_value_checks=None):
    lines = []
    lines.append("const __resp = pm.response.json();")
    lines.append("const __body = (pm.request.body && pm.request.body.mode === 'raw' && pm.request.body.raw) ? JSON.parse(pm.request.body.raw) : null;")
    # Presence of keys
    if fields:
        keys_list = ','.join([f"'{k}'" for k in fields])
        lines.append(
            f"pm.test('Model: {prefix} has expected keys', function () {{ pm.expect(__resp).to.include.keys({keys_list}); }});"
        )
    # Compare updatable fields with request body values
    for f in compare_fields:
        lines.append(
            f"pm.test('Model: {prefix} {f} matches request', function () {{ if (__body && __body.hasOwnProperty('{f}')) pm.expect(__resp['{f}']).to.eql(__body['{f}']); }});"
        )
    if extra_value_checks:
        lines.extend(extra_value_checks)
    return lines


def detect_resource(req: dict) -> str | None:
    path = (req or {}).get('url', {}).get('path') or []
    parts = [lower(p) for p in path]
    for key in ('categories', 'products', 'payment', 'orders', 'orderdetails', 'auth'):
        if key in parts:
            return key
    return None


def is_single_get(req: dict) -> bool:
    method = (req or {}).get('method', '').upper()
    if method != 'GET':
        return False
    path = (req or {}).get('url', {}).get('path') or []
    return len(path) >= 3 and path[-1] not in ('',) and all(ch.isdigit() for ch in str(path[-1]))


def update_item(item: dict):
    req = item.get('request') or {}
    method = (req.get('method') or '').upper()
    resource = detect_resource(req)
    if not resource:
        return
    name = item.get('name') or ''

    def should_skip_model_checks(nm: str) -> bool:
        nm_l = nm.lower()
        keywords = ['invalid', 'not found', 'duplicate', 'unauthorized', 'bad request', 'missing', 'negative', 'zero', 'error']
        return any(k in nm_l for k in keywords)

    # Helper to clean previously added model lines for error-case items
    if should_skip_model_checks(name):
        ev = ensure_test_event(item)
        cleaned = []
        for line in ev['script']['exec']:
            if isinstance(line, str) and ('Model:' in line or line.strip().startswith('const __resp') or line.strip().startswith('const __payload') or line.strip().startswith('const __body')):
                continue
            cleaned.append(line)
        ev['script']['exec'] = cleaned
        return
    if resource == 'auth':
        # Specific auth checks
        name = item.get('name') or ''
        ev = ensure_test_event(item)
        lines = []
        if 'Login' in name or 'Register' in name or 'Refresh' in name:
            fields = MODEL_FIELDS['auth']['authResponse']
            user_fields = MODEL_FIELDS['auth']['user']
            lines.append("const __auth = pm.response.json();")
            lines.append(
                "pm.test('Model: AuthResponse contains tokens and user', function () { pm.expect(__auth).to.include.keys('accessToken','refreshToken','expires','user'); });"
            )
            lines.append(
                "pm.test('Model: User object contains expected keys', function () { pm.expect(__auth.user).to.include.keys('userId','username','email','firstName','lastName','createdDate','isActive','role'); });"
            )
            # Compare login/register username/email
            if 'Login' in name or 'Register' in name:
                lines.append("const __body = (pm.request.body && pm.request.body.mode === 'raw' && pm.request.body.raw) ? JSON.parse(pm.request.body.raw) : null;")
                lines.append(
                    "pm.test('Model: user.username matches request', function () { if (__body && __body.username) pm.expect(__auth.user.username).to.eql(__body.username); });"
                )
                if 'Register' in name:
                    lines.append(
                        "pm.test('Model: user.email matches request', function () { if (__body && __body.email) pm.expect(__auth.user.email).to.eql(__body.email); });"
                    )
        elif 'user/' in '/'.join([lower(x) for x in (req.get('url') or {}).get('path') or []]):
            lines.append("const __user = pm.response.json();")
            lines.append(
                "pm.test('Model: GetUser returns expected keys', function () { pm.expect(__user).to.include.keys('userId','username','email','firstName','lastName','createdDate','isActive','role'); });"
            )
        add_lines(ev, lines)
        return

    # Skip select-based responses for strict checks
    if is_select_request(req, name):
        return

    ev = ensure_test_event(item)
    lines = []

    singular_map = {
        'categories': 'category',
        'products': 'product',
        'orders': 'order',
        'orderdetails': 'orderDetail',
        'payment': 'payment'
    }
    singular = singular_map.get(resource, resource[:-1] if resource.endswith('s') else resource)

    # If there are existing model lines that don't fit the endpoint shape, replace them
    def replace_model_block(ev, new_lines):
        existing = ev['script']['exec']
        cleaned = []
        for line in existing:
            if isinstance(line, str) and ('Model:' in line or line.strip().startswith('const __resp') or line.strip().startswith('const __payload') or line.strip().startswith('const __arr') or line.strip().startswith('const __body')):
                continue
            cleaned.append(line)
        ev['script']['exec'] = cleaned + new_lines

    if method in ('POST', 'PUT'):
        fields = MODEL_FIELDS[resource]['single']
        mutable = MODEL_FIELDS[resource]['mutable']
        candidate = build_compare_lines(singular, fields, mutable)
        if any('Model:' in l for l in ev['script']['exec']):
            replace_model_block(ev, candidate)
        else:
            lines.extend(candidate)
    elif method == 'GET':
        if is_single_get(req):
            fields = MODEL_FIELDS[resource]['single']
            candidate = []
            candidate.append("const __resp = pm.response.json();")
            keys_list = ','.join([f"'{k}'" for k in fields])
            candidate.append(
                f"pm.test('Model: {singular} has expected keys', function () {{ pm.expect(__resp).to.include.keys({keys_list}); }});"
            )
            if any('Model:' in l for l in ev['script']['exec']):
                replace_model_block(ev, candidate)
            else:
                lines.extend(candidate)
        else:
            parts = [lower(p) for p in (req.get('url') or {}).get('path') or []]
            returns_array = ('category' in parts and resource == 'products') or ('order' in parts and resource == 'orderdetails')
            if returns_array:
                # Array format
                fields = MODEL_FIELDS[resource]['single']
                keys_list = ','.join([f"'{k}'" for k in fields])
                candidate = []
                candidate.append("const __arr = pm.response.json();")
                candidate.append("pm.test('Model: Array response', function () { pm.expect(__arr).to.be.an('array'); });")
                candidate.append(
                    f"pm.test('Model: Array items include expected keys', function () {{ if (__arr && __arr.length) pm.expect(__arr[0]).to.include.keys({keys_list}); }});"
                )
                if any('Model:' in l for l in ev['script']['exec']):
                    # print for debug
                    # console prints are harmless in Postman exporter but avoid adding to JSON
                    # We'll not include prints in test exec; this is an internal Python debug
                    pass
                    replace_model_block(ev, candidate)
                else:
                    lines.extend(candidate)
            else:
                # Paged list
                candidate = []
                candidate.append("const __payload = pm.response.json();")
                candidate.append(
                    "pm.test('Model: Paged payload has metadata', function () { pm.expect(__payload).to.have.keys('data','page','pageSize','totalCount','totalPages','hasPrevious','hasNext'); });"
                )
                fields = MODEL_FIELDS[resource]['single']
                keys_list = ','.join([f"'{k}'" for k in fields])
                candidate.append(
                    f"pm.test('Model: Items include expected keys', function () {{ if (__payload.data && __payload.data.length) pm.expect(__payload.data[0]).to.include.keys({keys_list}); }});"
                )
                if any('Model:' in l for l in ev['script']['exec']):
                    replace_model_block(ev, candidate)
                else:
                    lines.extend(candidate)

    add_lines(ev, lines)


def walk_items(items):
    for it in items:
        if 'item' in it:
            walk_items(it['item'])
        else:
            if it.get('request'):
                update_item(it)


def main():
    path = Path('postmanscipt.json')
    data = json.loads(path.read_text(encoding='utf-8'))
    walk_items(data.get('item', []))
    path.write_text(json.dumps(data, ensure_ascii=False, indent=2), encoding='utf-8')
    print('Updated model checks in postmanscipt.json')


if __name__ == '__main__':
    main()
