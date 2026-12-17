# Verdict run r-20261215-171639-8c7419de: passed

> Add promo codes to basket and checkout

promo-codes-checkout @ `af2c0445b42b` · compared with demo-base · existing-tests · 1m 08s

## Summary

- **Verdict:** Passed
- **Against the base:** 0 differ · 249 same · 0 new
- **Tests:** 249 passed, 0 failed, 0 skipped in 3 suite(s)
- **Evidence strength:** 1 of 5
  - [ ] Every planned behavior has a passing test: No test plan for this run
  - [x] Nothing broke against the base: Same results as the base
  - [ ] New tests fail without the change: Not checked by this version of Verdict
  - [~] Changed behavior tested on the running app: No changed behavior in the plan
  - [~] Requests and screens recorded: 0 of 0 planned tests have recorded evidence; 2 of 2 passing UI tests have a screenshot or video

## Recommended next steps

1. **OK: No blockers to merging.** Every suite passed.
2. **Do: Write a test plan for this change.** Without a plan, this report can't say which behaviors the tests prove.
   > Use verdict to create a test plan for this change in .verdict/plan.yaml, then write its tests and run them with verdict.

## 1. The change and its evidence

**There is no test plan, so this report can't say which behaviors are proven.**

Compared with demo-base (`ea5a234fcb`): 1 commit(s); 7 app file(s), 1 test file(s) changed.

- `af2c044` Add promo codes to basket and checkout

No test plan was found for this run (`.verdict/plan.yaml`).

## 2. Against the base

**Nothing that passed on the base breaks here. No new tests.**

249 same result on both, 0 different, 0 not comparable: no result on the base, 0 only on the base, 0 new on this branch.


## 3. How the app was exercised

**247 tests ran the app inside the test process. 2 drove the running app.**

| Suite | Kind | App | State | Passed | Failed | Error | Missing | Skipped |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| functional | api | in the tests | passed | 87 | 0 | 0 | 0 | 0 |
| publicapi | api | in the tests | passed | 160 | 0 | 0 | 0 | 0 |
| e2e | ui | web | passed | 2 | 0 | 0 | 0 | 0 |

Screenshots and video:

- e2e (ui): every passing test left a screenshot or video (2)

## How this run was set up

- Config: `.verdict/verdict.toml`
- Service **web**: `http://localhost:${PORT}` · start `dotnet run --no-build --no-launch-profile --project src/Web/Web.csproj --urls http://localhost:${PORT}` · env UseOnlyInMemoryDatabase=true, ASPNETCORE_ENVIRONMENT=Development
- Suite **functional** (api, dotnet): `dotnet test --project tests/FunctionalTests/FunctionalTests.csproj` · services: none: the tests host the app
- Suite **publicapi** (api, dotnet): `dotnet test --project tests/PublicApiIntegrationTests/PublicApiIntegrationTests.csproj --filter 'FullyQualifiedName!~PublicApiIntegrationTests.DependencyTests'` · services: none: the tests host the app
- Suite **e2e** (ui, dotnet): `dotnet test --project tests/EndToEndTests/EndToEndTests.csproj --filter 'FullyQualifiedName!~BasketTests.Cart_AddItem_ShowsExpectedTotal'` · services: web · env E2E_BASE_URL=${web.url}

Decisions recorded in the config:

- `.verdict/verdict.toml:1` eShopOnWeb functional suites: in-process HTML (functional), in-process API (publicapi), Playwright against the running Web app (e2e).
- `.verdict/verdict.toml:8` sqlserver: not needed, UseOnlyInMemoryDatabase=true (the seed runs at startup)
- `.verdict/verdict.toml:9` publicapi service: not started, the publicapi suite hosts PublicApi in-process
- `.verdict/verdict.toml:15` the basket cookie is Secure; browsers accept it from http://localhost only
- `.verdict/verdict.toml:25` WebApplicationFactory hosts the app in the test process
- `.verdict/verdict.toml:28` tests/PublicApiIntegrationTests/DependencyTests.cs: left out, checks assembly references, not the app
- `.verdict/verdict.toml:35` WebApplicationFactory hosts PublicApi in the test process
- `.verdict/verdict.toml:38` workaround: BasketTests#Cart_AddItem_ShowsExpectedTotal is a permanently skipped failure demo; verdict check picks it as its capture probe and errors
- `.verdict/verdict.toml:50` tests/AppHostTests: left out, inspects the Aspire app model without starting the app
- `.verdict/verdict.toml:51` tests/IntegrationTests, tests/UnitTests, tests/PublicApiUnitTests: unit and integration, run by the project's own build

## Run

- Run dir: `/Users/dev/work/projects/eShopOnWeb/.verdict/runs/r-20261215-171639-8c7419de`
- Verdict 0.0.0-dev+aff7a5d26874 · run hash sha256 `41d4b951d48b2b66f3309361e4971941d1c67bd83483db26b03434defb634ba6` (of SHA256SUMS)
- Full results: `results.ctrf.json`; in the browser: `verdict ui r-20261215-171639-8c7419de`
