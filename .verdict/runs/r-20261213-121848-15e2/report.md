# Verdict run r-20261213-121848-15e2: passed

> Set up verdict: web service in-memory, suites functional, publicapi and e2e

promo-codes @ `691363fa9b65` · new-tests · 19s · selected tests only

## Summary

- **Verdict:** Passed
- **Plan:** 3 of 4 behaviors pass
- **Against the base:** not compared
- **Tests:** 4 passed, 0 failed, 0 skipped in 2 suite(s)
- **Evidence strength:** 1 of 5
  - [~] Every planned behavior has a passing test: 3 of 4 behaviors pass
  - [ ] Nothing broke against the base: Not compared with a base
  - [ ] New tests fail without the change: Not checked by this version of Verdict
  - [~] Changed behavior tested on the running app: 1 of 3 changed behaviors reach the running app
  - [x] Requests and screens recorded: 4 of 4 planned tests have recorded evidence; 1 of 1 passing UI tests have a screenshot or video

## Recommended next steps

1. **OK: No blockers to merging.** The planned behaviors pass and nothing regressed.
2. **Do: Run the full suites.** This run selected some tests only. A verdict on the change needs a full run.
   > Use verdict to run all suites (verdict run, without --select) and report the VERDICT.
3. **Do: Compare with origin/main.** A comparison shows that nothing that worked before breaks.
   > Use verdict to run all suites against the base (verdict run --against origin/main) and report what differs.
4. **Do: Test P2, P3 on the running app.** These changed behaviors are only tested with the app inside the test process; the e2e suite drives the running app.
   > Use verdict to add a test to the e2e suite (ui) for plan item P2: "An expired promo code is rejected with a message", expecting: Posting EXPIRED20 shows 'This promo code has expired.' and the total stays $ 8.50. Add it to P2 in .verdict/plan.yaml and run the e2e suite.

## 1. The change and its evidence

**1 of 4 planned behaviors have no result (P4).**

Compared with origin/main (`79f36d3a25`): 2 commit(s); 6 app file(s), 7 test file(s) changed.

- `ea5a234` Set up verdict: web service in-memory, suites functional, publicapi and e2e
- `691363f` Add promo codes to the basket

Plan source: user request: 'Add promo codes to the basket: a valid code takes a percentage off, an expired or unknown code shows an error.'

| Item | Kind | Behavior | Expected | This branch | Base | Tests |
| --- | --- | --- | --- | --- | --- | --- |
| P1 | new (per user request: 'a valid code takes a percentage off') | Applying a valid promo code on the basket page lowers the total | With one .NET Black & White Mug ($8.50) and code SAVE10, the basket page shows subtotal $ 8.50, a promo line for SAVE10 and total $ 7.65; the code stays applied when the basket is reloaded | passes | - | `functional:dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest#ApplyPromoTakesTenPercentOffGivenSave10` passed<br>`e2e:dotnet:Microsoft.eShopWeb.EndToEndTests.Playwright.PromoCodeTests#Basket_ApplyValidPromoCode_ShowsDiscountedTotal` passed |
| P2 | new (per user request: 'an expired or unknown code shows an error') | An expired promo code is rejected with a message | Posting EXPIRED20 shows 'This promo code has expired.' and the total stays $ 8.50 | passes | - | `functional:dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest#ApplyPromoShowsExpiredMessageGivenExpiredCode` passed |
| P3 | new (per user request: 'an expired or unknown code shows an error') | An unknown promo code shows an error | Posting a code the shop doesn't have shows 'Unknown promo code.' and the total stays $ 8.50 | passes | - | `functional:dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest#ApplyPromoShowsErrorGivenUnknownCode` passed |
| P4 | parity | Without a promo code, basket totals and quantity updates behave as on the base | Adding items and updating quantities (to 49, to 0, to the maximum) show the same quantities and totals as before, e.g. 49 mugs cost $ 416.50 | not run | - | `functional:dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.IndexTest#OnPostUpdateTo50Successfully` not found<br>`functional:dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.IndexTest#AddsItemToBasketGivenCatalogItemId` not found<br>`functional:dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.IndexTest#IncrementsQuantityGivenSameItemAddedTwice` not found<br>`functional:dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.IndexTest#OnPostUpdateTo0EmptyBasket` not found<br>`functional:dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.IndexTest#OnPostUpdateToMaxQuantitySucceeds` not found |

Evidence the planned tests recorded:

- **P1** `dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest#ApplyPromoTakesTenPercentOffGivenSave10` (`artifacts/functional/Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest_ApplyPromoTakesTenPercentOffGivenSave10/`):
  - http: GET / → 200
  - http: POST /basket/index → 302
  - http: GET /Basket → 200
  - http: POST /basket/applypromo → 302
  - http: GET /Basket → 200
  - check: the basket total after SAVE10
  - http: GET /basket → 200
- **P1** `dotnet:Microsoft.eShopWeb.EndToEndTests.Playwright.PromoCodeTests#Basket_ApplyValidPromoCode_ShowsDiscountedTotal` (`artifacts/e2e/Microsoft.eShopWeb.EndToEndTests.Playwright.PromoCodeTests_Basket_ApplyValidPromoCode_ShowsDiscountedTotal/`):
  - ui: navigate "http://localhost:60850" / (open the catalog)
  - ui: click [ ADD TO BASKET ] /Basket (add the mug to the basket)
  - ui: fill Promo code "SAVE10" /Basket (type the promo code)
  - ui: see Total "$ 7.65" /Basket (see the discounted total)
  - video: `artifacts/e2e/Microsoft.eShopWeb.EndToEndTests.Playwright.PromoCodeTests_Basket_ApplyValidPromoCode_ShowsDiscountedTotal/page@8f744503b9adfdfc7fd97be1560e2f33.webm`
  - screenshot: `artifacts/e2e/Microsoft.eShopWeb.EndToEndTests.Playwright.PromoCodeTests_Basket_ApplyValidPromoCode_ShowsDiscountedTotal/04-see-the-discounted-total.png`
  - screenshot: `artifacts/e2e/Microsoft.eShopWeb.EndToEndTests.Playwright.PromoCodeTests_Basket_ApplyValidPromoCode_ShowsDiscountedTotal/01-open-the-catalog.png`
  - screenshot: `artifacts/e2e/Microsoft.eShopWeb.EndToEndTests.Playwright.PromoCodeTests_Basket_ApplyValidPromoCode_ShowsDiscountedTotal/02-add-the-mug-to-the-basket.png`
  - screenshot: `artifacts/e2e/Microsoft.eShopWeb.EndToEndTests.Playwright.PromoCodeTests_Basket_ApplyValidPromoCode_ShowsDiscountedTotal/03-type-the-promo-code.png`
- **P2** `dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest#ApplyPromoShowsExpiredMessageGivenExpiredCode` (`artifacts/functional/Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest_ApplyPromoShowsExpiredMessageGivenExpiredCode/`):
  - http: GET / → 200
  - http: POST /basket/index → 302
  - http: GET /Basket → 200
  - http: POST /basket/applypromo → 200
  - check: the expired code's message
- **P3** `dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest#ApplyPromoShowsErrorGivenUnknownCode` (`artifacts/functional/Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest_ApplyPromoShowsErrorGivenUnknownCode/`):
  - http: GET / → 200
  - http: POST /basket/index → 302
  - http: GET /Basket → 200
  - http: POST /basket/applypromo → 200
  - check: the unknown code's message

## 2. Against the base

**Not compared with a base, so this report can't show what changed against it.**


## 3. How the app was exercised

**3 tests ran the app inside the test process. 1 drove the running app.**

| Suite | Kind | App | State | Passed | Failed | Error | Missing | Skipped |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| functional | api | in the tests | passed | 3 | 0 | 0 | 0 | 0 |
| e2e | ui | web | passed | 1 | 0 | 0 | 0 | 0 |

Screenshots and video:

- e2e (ui): every passing test left a screenshot or video (1)

Lint: 3 file(s), 21 test(s), 0 error(s), 0 warning(s).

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

- Run dir: `/Users/dserebro/work/projects/eShopOnWeb/.verdict/runs/r-20261213-121848-15e2`
- Verdict 0.0.0-dev · run hash sha256 `a15c28e54835f79a1ce1efcf11062096d3b9f8f95ee3038a878f2660ab009c38` (of SHA256SUMS)
- Full results: `results.ctrf.json`; in the browser: `verdict ui r-20261213-121848-15e2`
