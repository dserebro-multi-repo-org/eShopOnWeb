# Verdict run r-20261215-173622-194ac8dd: failed

> Add promo codes to basket and checkout

promo-codes-checkout @ `a38a94a946d4` · compared with demo-base · verify-1 · 1m 18s

## Summary

- **Verdict:** Failed
- **Plan:** 4 of 5 behaviors pass
- **Against the base:** 0 differ · 249 same · 5 new
- **Tests:** 252 passed, 2 failed, 0 skipped in 3 suite(s)
- **Evidence strength:** 2 of 5
  - [~] Every planned behavior has a passing test: 4 of 5 behaviors pass
  - [x] Nothing broke against the base: Same results as the base
  - [ ] New tests fail without the change: Not checked by this version of Verdict
  - [~] Changed behavior tested on the running app: 1 of 4 changed behaviors reach the running app
  - [x] Requests and screens recorded: 9 of 9 planned tests have recorded evidence; 2 of 2 passing UI tests have a screenshot or video

## Recommended next steps

1. **Fix: Fix 2 failing tests.** PromoCodeTest#PlacedOrderIsChargedDiscountedTotalGivenSave10, PromoCodeTests#Checkout_WithValidPromoCode_ChargesDiscountedTotal
   > Use verdict: in run r-20261215-173622-194ac8dd these tests fail: dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest#PlacedOrderIsChargedDiscountedTotalGivenSave10, dotnet:Microsoft.eShopWeb.EndToEndTests.Playwright.PromoCodeTests#Checkout_WithValidPromoCode_ChargesDiscountedTotal. For each, find out whether the code or the test is wrong from its message and the logs, fix the cause without weakening the test, and rerun them with verdict run --select.
2. **Do: Test P1, P3, P4 on the running app.** These changed behaviors are only tested with the app inside the test process; the e2e suite drives the running app.
   > Use verdict to add a test to the e2e suite (ui) for plan item P1: "Applying a valid promo code on the basket page lowers the total", expecting: With one .NET Black & White Mug ($8.50) and code SAVE10, the basket page shows subtotal $ 8.50, a promo line for SAVE10 and total $ 7.65; the code stays applied when the basket is reloaded. Add it to P1 in .verdict/plan.yaml and run the e2e suite.

## 1. The change and its evidence

**1 of 5 planned behaviors fail: P2.**

Compared with demo-base (`ea5a234fcb`): 2 commit(s); 7 app file(s), 3 test file(s) changed.

- `af2c044` Add promo codes to basket and checkout
- `a38a94a` Test promo codes from the basket to the placed order

Plan source: user request: 'Add promo codes: a shopper enters a code in the basket, a valid code takes a percentage off the order, an expired or unknown code shows an error.'

| Item | Kind | Behavior | Expected | This branch | Base | Tests |
| --- | --- | --- | --- | --- | --- | --- |
| P1 | new (per user request: 'a shopper enters a code in the basket, a valid code takes a percentage off') | Applying a valid promo code on the basket page lowers the total | With one .NET Black & White Mug ($8.50) and code SAVE10, the basket page shows subtotal $ 8.50, a promo line for SAVE10 and total $ 7.65; the code stays applied when the basket is reloaded | passes | new | `functional:dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest#ApplyPromoTakesTenPercentOffGivenSave10` passed |
| P2 | new (per user request: 'a valid code takes a percentage off the order') | An order placed with a valid promo code is charged the discounted total | With one mug and SAVE10, checkout shows total $ 7.65, and after paying, the order in My Orders has total $ 7.65, not $ 8.50 | fails | new | `functional:dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest#PlacedOrderIsChargedDiscountedTotalGivenSave10` failed<br>`e2e:dotnet:Microsoft.eShopWeb.EndToEndTests.Playwright.PromoCodeTests#Checkout_WithValidPromoCode_ChargesDiscountedTotal` failed |
| P3 | new (per user request: 'an expired or unknown code shows an error') | An expired promo code is rejected with a message | Posting EXPIRED20 shows 'This promo code has expired.' and the total stays $ 8.50 | passes | new | `functional:dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest#ApplyPromoShowsExpiredMessageGivenExpiredCode` passed |
| P4 | new (per user request: 'an expired or unknown code shows an error') | An unknown promo code shows an error | Posting a code the shop doesn't have shows 'Unknown promo code.' and the total stays $ 8.50 | passes | new | `functional:dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest#ApplyPromoShowsErrorGivenUnknownCode` passed |
| P5 | parity | Without a promo code, basket totals and checkout behave as on the base | 49 mugs cost $ 416.50 in the basket; paying for a basket places the order, empties the basket and lists the order in My Orders | passes | same | `functional:dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.IndexTest#OnPostUpdateTo50Successfully` passed<br>`functional:dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.CheckoutTest#SucessfullyPay` passed<br>`functional:dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.CheckoutTest#EmptiesBasketAfterSuccessfulCheckout` passed<br>`functional:dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Order.MyOrdersOnGet#ListsPlacedOrderWithWorkingDetailLink` passed |

Evidence the planned tests recorded:

- **P1** `dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest#ApplyPromoTakesTenPercentOffGivenSave10` (`artifacts/functional/Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest_ApplyPromoTakesTenPercentOffGivenSave10/`):
  - http: GET / → 200
  - http: POST /basket/index → 302
  - http: GET /Basket → 200
  - http: POST /basket/applypromo → 302
  - http: GET /Basket → 200
  - check: the basket total after SAVE10
  - http: GET /basket → 200
- **P2** `dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest#PlacedOrderIsChargedDiscountedTotalGivenSave10` (`artifacts/functional/Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest_PlacedOrderIsChargedDiscountedTotalGivenSave10/`):
  - http: GET /identity/account/login → 200
  - http: POST /identity/account/login → 302
  - http: GET / → 200
  - http: GET / → 200
  - http: POST /basket/index → 302
  - http: GET /Basket → 200
  - http: POST /basket/applypromo → 302
  - http: GET /Basket → 200
  - http: GET /basket/checkout → 200
  - http: POST /basket/checkout → 302
  - http: GET /Basket/Success → 200
  - http: GET /order/my-orders → 200
  - … 1 more
- **P2** `dotnet:Microsoft.eShopWeb.EndToEndTests.Playwright.PromoCodeTests#Checkout_WithValidPromoCode_ChargesDiscountedTotal` (`artifacts/e2e/Microsoft.eShopWeb.EndToEndTests.Playwright.PromoCodeTests_Checkout_WithValidPromoCode_ChargesDiscountedTotal/`):
  - ui: click [ ADD TO BASKET ] /Basket (add the mug to the basket)
  - ui: fill Promo code "SAVE10" /Basket (apply SAVE10)
  - ui: see Total "$ 7.65" /Basket/Checkout (review the order at checkout)
  - ui: click [ Pay Now ] /Basket/Success (pay)
  - ui: navigate "http://localhost:61389/order/my-orders" /order/my-orders (open My Orders)
  - screenshot: `artifacts/e2e/Microsoft.eShopWeb.EndToEndTests.Playwright.PromoCodeTests_Checkout_WithValidPromoCode_ChargesDiscountedTotal/01-add-the-mug-to-the-basket.png`
  - video: `artifacts/e2e/Microsoft.eShopWeb.EndToEndTests.Playwright.PromoCodeTests_Checkout_WithValidPromoCode_ChargesDiscountedTotal/page@1e1595b135612f638dbb4fcbc98f54fb.webm`
  - screenshot: `artifacts/e2e/Microsoft.eShopWeb.EndToEndTests.Playwright.PromoCodeTests_Checkout_WithValidPromoCode_ChargesDiscountedTotal/04-pay.png`
  - screenshot: `artifacts/e2e/Microsoft.eShopWeb.EndToEndTests.Playwright.PromoCodeTests_Checkout_WithValidPromoCode_ChargesDiscountedTotal/03-review-the-order-at-checkout.png`
  - screenshot: `artifacts/e2e/Microsoft.eShopWeb.EndToEndTests.Playwright.PromoCodeTests_Checkout_WithValidPromoCode_ChargesDiscountedTotal/02-apply-save10.png`
  - screenshot: `artifacts/e2e/Microsoft.eShopWeb.EndToEndTests.Playwright.PromoCodeTests_Checkout_WithValidPromoCode_ChargesDiscountedTotal/05-open-my-orders.png`
- **P3** `dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest#ApplyPromoShowsExpiredMessageGivenExpiredCode` (`artifacts/functional/Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest_ApplyPromoShowsExpiredMessageGivenExpiredCode/`):
  - http: GET / → 200
  - http: POST /basket/index → 302
  - http: GET /Basket → 200
  - http: POST /basket/applypromo → 200
  - check: the expired code's message
- **P4** `dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest#ApplyPromoShowsErrorGivenUnknownCode` (`artifacts/functional/Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest_ApplyPromoShowsErrorGivenUnknownCode/`):
  - http: GET / → 200
  - http: POST /basket/index → 302
  - http: GET /Basket → 200
  - http: POST /basket/applypromo → 200
  - check: the unknown code's message
- **P5** `dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.IndexTest#OnPostUpdateTo50Successfully` (`artifacts/functional/Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.IndexTest_OnPostUpdateTo50Successfully/`):
  - http: GET / → 200
  - http: POST /basket/index → 302
  - http: GET /Basket → 200
  - http: POST /basket/update → 200
- **P5** `dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.CheckoutTest#SucessfullyPay` (`artifacts/functional/Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.CheckoutTest_SucessfullyPay/`):
  - http: GET / → 200
  - http: POST /basket/index → 302
  - http: GET /Basket → 200
  - http: GET /Identity/Account/Login → 200
  - http: POST /Identity/Account/Login?ReturnUrl=%2FBasket%2FCheckout → 302
  - http: GET /Basket/Checkout → 200
  - http: POST /basket/checkout → 302
  - http: GET /Basket/Success → 200
- **P5** `dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.CheckoutTest#EmptiesBasketAfterSuccessfulCheckout` (`artifacts/functional/Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.CheckoutTest_EmptiesBasketAfterSuccessfulCheckout/`):
  - http: GET /identity/account/login → 200
  - http: POST /identity/account/login → 302
  - http: GET / → 200
  - http: GET / → 200
  - http: POST /basket/index → 302
  - http: GET /Basket → 200
  - http: POST /basket/checkout → 302
  - http: GET /Basket/Success → 200
  - http: GET /basket → 200
- **P5** `dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Order.MyOrdersOnGet#ListsPlacedOrderWithWorkingDetailLink` (`artifacts/functional/Microsoft.eShopWeb.FunctionalTests.Web.Pages.Order.MyOrdersOnGet_ListsPlacedOrderWithWorkingDetailLink/`):
  - http: GET /identity/account/login → 200
  - http: POST /identity/account/login → 302
  - http: GET / → 200
  - http: GET / → 200
  - http: POST /basket/index → 302
  - http: GET /Basket → 200
  - http: POST /basket/checkout → 302
  - http: GET /Basket/Success → 200
  - http: GET /order/my-orders → 200
  - http: GET /order/detail/6 → 200

## 2. Against the base

**Nothing that passed on the base breaks here. 5 new tests, all from the plan.**

249 same result on both, 0 different, 0 not comparable: no result on the base, 0 only on the base, 5 new on this branch.

New on this branch:

- `dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest#PlacedOrderIsChargedDiscountedTotalGivenSave10` (P2)
- `dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest#ApplyPromoShowsErrorGivenUnknownCode` (P4)
- `dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest#ApplyPromoTakesTenPercentOffGivenSave10` (P1)
- `dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest#ApplyPromoShowsExpiredMessageGivenExpiredCode` (P3)
- `dotnet:Microsoft.eShopWeb.EndToEndTests.Playwright.PromoCodeTests#Checkout_WithValidPromoCode_ChargesDiscountedTotal` (P2)

## 3. How the app was exercised

**251 tests ran the app inside the test process. 3 drove the running app.**

| Suite | Kind | App | State | Passed | Failed | Error | Missing | Skipped |
| --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |
| functional | api | in the tests | failed | 90 | 1 | 0 | 0 | 0 |
| publicapi | api | in the tests | passed | 160 | 0 | 0 | 0 | 0 |
| e2e | ui | web | failed | 2 | 1 | 0 | 0 | 0 |

Screenshots and video:

- e2e (ui): every passing test left a screenshot or video (2)

### Not passing (2)

- `dotnet:Microsoft.eShopWeb.FunctionalTests.Web.Pages.Basket.PromoCodeTest#PlacedOrderIsChargedDiscountedTotalGivenSave10` failed: Assert.Equal() Failure: Strings differ
- `dotnet:Microsoft.eShopWeb.EndToEndTests.Playwright.PromoCodeTests#Checkout_WithValidPromoCode_ChargesDiscountedTotal` failed: Microsoft.Playwright.PlaywrightAssertionException : Locator expected to contain text '$ 7.65'

Lint: 5 file(s), 31 test(s), 0 error(s), 0 warning(s).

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

- Run dir: `/Users/dev/work/projects/eShopOnWeb/.verdict/runs/r-20261215-173622-194ac8dd`
- Verdict 0.0.0-dev+aff7a5d26874 · run hash sha256 `75ed6cb6cda61e46e0870a03f1b9e75ac06fd212cdc0110f4bc8a3d491063205` (of SHA256SUMS)
- Full results: `results.ctrf.json`; in the browser: `verdict ui r-20261215-173622-194ac8dd`
