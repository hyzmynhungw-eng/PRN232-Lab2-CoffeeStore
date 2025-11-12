import json
from pathlib import Path
p = Path('CoffeeStore-API-Tests.postman_collection.json')
data = json.loads(p.read_text(encoding='utf-8'))

endpoints = []

def walk(items):
    for it in items:
        if 'item' in it:
            yield from walk(it['item'])
        else:
            req = it.get('request', {})
            method = req.get('method')
            url = req.get('url', {})
            raw = url.get('raw') or ''
            endpoints.append((method, raw, it.get('name')))

list(walk(data['item']))

uniq = []
seen = set()
for m, u, n in endpoints:
    key = (m, u)
    if key not in seen:
        seen.add(key)
        uniq.append((m, u, n))

for m, u, n in uniq:
    print(f"{m:6} {u} :: {n}")
