#!/usr/bin/env python3
import json
import sys
import urllib.error
import urllib.request
import uuid

base = sys.argv[1] if len(sys.argv) > 1 else "http://localhost:5175"

def request(method, path, expected, payload=None):
    body = None if payload is None else json.dumps(payload).encode()
    req = urllib.request.Request(base + path, data=body, method=method, headers={"Content-Type": "application/json"})
    try:
        res = urllib.request.urlopen(req, timeout=20)
    except urllib.error.HTTPError as error:
        res = error
    raw = res.read()
    if res.code != expected:
        raise AssertionError(f"{method} {path}: wanted {expected}, got {res.code}: {raw[:250]}")
    print(f"HTTP {res.code}  {method:6} {path}", flush=True)
    return (json.loads(raw) if raw else None), res.headers

route = "/api/movies"
request("GET", route, 200)
request("POST", route, 400, {"title": " ", "genre": "Тест", "year": 1000, "rating": 15})
data = {"title": "Тест " + uuid.uuid4().hex[:12], "genre": "Документальний", "year": 2024, "rating": 8.5}
movie, headers = request("POST", route, 201, data)
path = f"{route}/{movie['id']}"
try:
    assert headers["Location"].endswith(path)
    assert request("GET", path, 200)[0]["title"] == data["title"]
    data["title"] += " · оновлено"
    request("PUT", path, 204, data)
    assert request("GET", path, 200)[0]["title"] == data["title"]
finally:
    request("DELETE", path, 204)
request("GET", path, 404)
request("PUT", path, 404, data)
request("DELETE", path, 404)
