import os
import requests
import pytest

API = os.environ.get("PUBLIC_API_URL", "http://localhost:5099") + "/api"


@pytest.fixture(autouse=True)
def health():
    assert requests.get(f"{API}/catalog-brands", timeout=10).status_code == 200


def _token(user):
    r = requests.post(f"{API}/authenticate", json={"userName": user, "password": "Pass@word1"}, timeout=20)
    assert r.status_code == 200
    b = r.json()
    assert b["result"] is True and b["token"]
    return b["token"]


def test_catalog_brands():
    r = requests.get(f"{API}/catalog-brands", timeout=10)
    assert r.status_code == 200
    assert len(r.json()["catalogBrands"]) == 5


def test_catalog_types():
    r = requests.get(f"{API}/catalog-types", timeout=10)
    assert r.status_code == 200
    assert len(r.json()["catalogTypes"]) > 0


def test_authenticate_success():
    assert _token("admin@eshop.test")


def test_authenticate_bad_password():
    r = requests.post(f"{API}/authenticate", json={"userName": "admin@eshop.test", "password": "wrong"}, timeout=20)
    assert r.status_code in (401, 200)
    if r.status_code == 200:
        assert r.json()["result"] is False


def test_catalog_item_not_found():
    assert requests.get(f"{API}/catalog-items/999999", timeout=10).status_code == 404


def test_catalog_create_requires_auth():
    r = requests.post(f"{API}/catalog-items", json={"name": "x", "description": "x", "price": 1,
                      "catalogBrandId": 1, "catalogTypeId": 1}, timeout=10)
    assert r.status_code in (401, 403)


def test_catalog_item_crud():
    tok = _token("productmgr@eshop.test")
    h = {"Authorization": f"Bearer {tok}"}
    body = {"name": "ftrun_item", "description": "d", "price": 12.5, "catalogBrandId": 1,
            "catalogTypeId": 1, "pictureUri": "", "pictureBase64": "", "pictureName": ""}
    r = requests.post(f"{API}/catalog-items", json=body, headers=h, timeout=20)
    assert r.status_code in (200, 201)
    iid = r.json()["catalogItem"]["id"]
    try:
        g = requests.get(f"{API}/catalog-items/{iid}", timeout=10)
        assert g.status_code == 200 and g.json()["catalogItem"]["name"] == "ftrun_item"
    finally:
        d = requests.delete(f"{API}/catalog-items/{iid}", headers=h, timeout=10)
        assert d.status_code in (200, 204)
    assert requests.get(f"{API}/catalog-items/{iid}", timeout=10).status_code == 404
