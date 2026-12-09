import os
import subprocess

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
CSPROJ = "src/eShopWeb.MigrationService/eShopWeb.MigrationService.csproj"
SECRET = "S3cr3tP4ss_ftrun"


def run(extra_env=None):
    env = {k: v for k, v in os.environ.items() if not k.startswith("ConnectionStrings__")}
    env.update(extra_env or {})
    return subprocess.run(["dotnet", "run", "--project", CSPROJ, "--no-build", "-c", "Debug"],
                          cwd=ROOT, env=env, capture_output=True, text=True, timeout=120)


def test_exit0_without_connection_strings():
    p = run()
    out = p.stdout + p.stderr
    assert p.returncode == 0, out
    assert "CatalogConnection configured: False" in out
    assert "IdentityConnection configured: False" in out


def test_exit0_with_connection_strings_and_no_secret_leak():
    p = run({
        "ConnectionStrings__CatalogConnection": f"Server=x;Database=c;User Id=sa;Password={SECRET}",
        "ConnectionStrings__IdentityConnection": f"Server=x;Database=i;User Id=sa;Password={SECRET}",
    })
    out = p.stdout + p.stderr
    assert p.returncode == 0, out
    assert "CatalogConnection configured: True" in out
    assert "IdentityConnection configured: True" in out
    assert SECRET not in out


def test_partial_connection_strings():
    p = run({"ConnectionStrings__CatalogConnection": "Server=x;Database=c"})
    out = p.stdout + p.stderr
    assert p.returncode == 0, out
    assert "CatalogConnection configured: True" in out
    assert "IdentityConnection configured: False" in out
