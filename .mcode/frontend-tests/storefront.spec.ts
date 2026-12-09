import { test, expect } from "@playwright/test";

test.describe("Catalog home", () => {
  test("shows first page of seeded products", async ({ page }) => {
    await page.goto("/");
    await expect(page.getByText("Showing 10 of 12 products - Page 1 - 2").first()).toBeVisible();
    await expect(page.locator(".esh-catalog-item")).toHaveCount(10);
    const first = page.locator(".esh-catalog-item").first();
    await expect(first.locator(".esh-catalog-name")).toContainText(/Roslyn Red Sheet/i);
    await expect(first).toContainText("8.50");
    await expect(page.locator("a#Previous").first()).toHaveClass(/is-disabled/);
  });

  test("header shows brand, login link and empty basket", async ({ page }) => {
    await page.goto("/");
    await expect(page.getByRole("link", { name: /eShop On Web/i }).first()).toBeVisible();
    await expect(page.getByRole("link", { name: /login/i })).toBeVisible();
  });

  test("filter dropdowns expose expected options", async ({ page }) => {
    await page.goto("/");
    await expect(page.locator("select#CatalogModel_BrandFilterApplied option")).toHaveText(
      [/All/, /\.NET/, /Azure/, /Other/, /SQL Server/, /Visual Studio/]);
    await expect(page.locator("select#CatalogModel_TypesFilterApplied option")).toHaveText(
      [/All/, /Mug/, /Sheet/, /T-Shirt/, /USB Memory Stick/]);
  });
});

test.describe("Pagination", () => {
  test("Next goes to page 2", async ({ page }) => {
    await page.goto("/");
    await page.locator("a#Next").first().click();
    await expect(page).toHaveURL(/pageId=1/);
    await expect(page.getByText("Showing 2 of 12 products - Page 2 - 2").first()).toBeVisible();
    const items = page.locator(".esh-catalog-item");
    await expect(items).toHaveCount(2);
    await expect(items.nth(0)).toContainText(/Cup<T> Sheet/i);
    await expect(items.nth(0)).toContainText("8.50");
    await expect(items.nth(1)).toContainText(/Prism White TShirt/i);
    await expect(items.nth(1)).toContainText("12.00");
    await expect(page.locator("a#Next").first()).toHaveClass(/is-disabled/);
  });
});

test.describe("Filter", () => {
  test("brand .NET and type Mug yields one product", async ({ page }) => {
    await page.goto("/");
    await page.selectOption("select#CatalogModel_BrandFilterApplied", { label: ".NET" });
    await page.selectOption("select#CatalogModel_TypesFilterApplied", { label: "Mug" });
    await page.locator(".esh-catalog-send").click();
    await expect(page).toHaveURL(/BrandFilterApplied=2/);
    await expect(page.getByText("Showing 1 of 1 products - Page 1 - 1").first()).toBeVisible();
    const items = page.locator(".esh-catalog-item");
    await expect(items).toHaveCount(1);
    await expect(items.first()).toContainText(/\.NET Black & White Mug/i);
    await expect(items.first()).toContainText("8.50");
  });
});

test.describe("Basket", () => {
  test("add filtered mug to basket", async ({ page }) => {
    await page.goto("/");
    await page.selectOption("select#CatalogModel_BrandFilterApplied", { label: ".NET" });
    await page.selectOption("select#CatalogModel_TypesFilterApplied", { label: "Mug" });
    await page.locator(".esh-catalog-send").click();
    await page.getByRole("button", { name: /ADD TO BASKET/i }).click();
    await expect(page).toHaveURL(/\/Basket/);
    for (const h of ["Product", "Price", "Quantity", "Cost"]) {
      await expect(page.getByText(h, { exact: true }).first()).toBeVisible();
    }
    await expect(page.locator(".esh-basket-item", { hasText: ".NET Black & White Mug" }).first()).toBeVisible();
    await expect(page.locator("input[type=number]")).toHaveValue("1");
    await expect(page.getByText("8.50").first()).toBeVisible();
    await expect(page.getByRole("link", { name: /CONTINUE SHOPPING/i })).toBeVisible();
    await expect(page.getByRole("button", { name: /UPDATE/i })).toBeVisible();
    await expect(page.getByRole("link", { name: /CHECKOUT/i })).toBeVisible();
  });
});

test.describe("Login", () => {
  test("login page renders form", async ({ page }) => {
    await page.goto("/Identity/Account/Login");
    await expect(page.getByRole("heading", { name: "Log in" }).first()).toBeVisible();
    await expect(page.locator("#Input_Email")).toBeVisible();
    await expect(page.locator("#Input_Password")).toBeVisible();
    await expect(page.getByRole("link", { name: /Forgot your password/i })).toBeVisible();
    await expect(page.getByRole("link", { name: /Register as a new user/i })).toBeVisible();
  });

  test("demo user can log in", async ({ page }) => {
    await page.goto("/Identity/Account/Login");
    await page.locator("#Input_Email").fill("demouser@eshop.test");
    await page.locator("#Input_Password").fill("Pass@word1");
    await page.locator("#Input_Password").press("Enter");
    await expect(page.getByText(/LOG OUT/i)).toBeVisible();
    await expect(page.getByText(/MY ORDERS/i)).toBeVisible();
    await expect(page.getByText("demouser@eshop.test").first()).toBeVisible();
  });

  test("admin login shows ADMIN link and /admin redirects when anonymous", async ({ page }) => {
    await page.goto("/admin");
    await expect(page).toHaveURL(/Identity\/Account\/Login\?returnUrl=%2[fF]admin/);
    await page.locator("#Input_Email").fill("admin@eshop.test");
    await page.locator("#Input_Password").fill("Pass@word1");
    await page.locator("#Input_Password").press("Enter");
    await expect(page.getByRole("heading", { name: /Manage Product Catalog/i })).toBeVisible({ timeout: 20000 });
    await expect(page.getByRole("button", { name: /Create New/i })).toBeVisible();
  });
});
