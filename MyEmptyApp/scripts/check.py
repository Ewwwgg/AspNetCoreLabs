"""Smoke tests against a running MyEmptyApp. Python 3, no extra packages."""
import json
import os
from urllib.error import HTTPError
from urllib.request import Request, urlopen

base = os.environ.get("APP_URL", "http://localhost:5171").rstrip("/")

def request(path, *, body=None, headers=None, method=None, status=200):
    req = Request(base + path, data=body, headers=headers or {}, method=method)
    try:
        response = urlopen(req, timeout=10)
    except HTTPError as error:
        response = error
    with response:
        assert response.code == status, (path, response.code, status)
        return response.headers, response.read().decode()

def passed(label):
    print("PASS:", label, flush=True)

assert request("/")[1] == "Hello World!"
passed("GET / -> 200, Hello World!")
assert "Про застосунок" in request("/about")[1]
assert "Контакти" in request("/contact")[1]
passed("GET /about & /contact -> 200")
assert "Вебкалькулятор" in request("/calculator")[1]
assert ".field-row" in request("/site.css")[1]
passed("GET /calculator & /site.css -> 200, static files")
data = {"label": "Привіт", "values": [4, 2.5, None]}
headers = {"Content-Type": "application/json"}
assert json.loads(request("/echo", body=json.dumps(data).encode(), headers=headers)[1]) == data
passed("POST /echo -> 200, JSON round trip")
request("/echo", body=b"{", headers=headers, status=400)
request("/echo", body=b"text", headers={"Content-Type": "text/plain"}, status=415)
request("/not-found", status=404)
passed("HTTP errors -> 400, 415, 404")
origin = "http://localhost:5173"
response_headers, _ = request("/echo", headers={"Origin": origin,
    "Access-Control-Request-Method": "POST",
    "Access-Control-Request-Headers": "content-type"}, method="OPTIONS", status=204)
assert response_headers.get("Access-Control-Allow-Origin") == origin
response_headers, _ = request("/about", headers={"Origin": "https://unconfigured.invalid"})
assert response_headers.get("Access-Control-Allow-Origin") is None
passed("CORS -> configured origin only")
