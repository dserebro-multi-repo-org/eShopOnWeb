import os
import requests
import pytest

BASE = os.environ.get("WEB_BASE_URL", "http://localhost:5010")


@pytest.fixture(autouse=True)
def health():
    assert requests.get(f"{BASE}/alive", timeout=10).status_code == 200


def test_alive():
    r = requests.get(f"{BASE}/alive", timeout=10)
    assert r.status_code == 200
    assert r.text.strip() == "Healthy"


def test_catalog_home_seeded():
    r = requests.get(f"{BASE}/", timeout=20)
    assert r.status_code == 200
    assert "esh-catalog-thumbnail" in r.text


def test_catalog_second_page():
    r = requests.get(f"{BASE}/?pageId=1", timeout=20)
    assert r.status_code == 200
    assert "esh-catalog-thumbnail" in r.text


def test_catalog_filter_by_type():
    r = requests.get(f"{BASE}/?CatalogModel.TypesFilterApplied=2", timeout=20)
    assert r.status_code == 200
    assert "esh-catalog-thumbnail" in r.text


def test_login_page():
    r = requests.get(f"{BASE}/Identity/Account/Login", timeout=20)
    assert r.status_code == 200
    assert "password" in r.text.lower()


def test_unknown_route_404():
    r = requests.get(f"{BASE}/definitely-not-a-route", timeout=10)
    assert r.status_code == 404
