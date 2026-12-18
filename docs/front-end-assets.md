---
layout: default
title: Front-end assets
nav_order: 8
---

# Front-end assets (Web project)

## Library delivery

Third-party libraries are restored with [LibMan](https://learn.microsoft.com/aspnet/core/client-side/libman/) (`src/Web/libman.json`, provider `jsdelivr`) into `src/Web/wwwroot/lib` (git-ignored, restored at build time).

| Library | Version | Local path under `wwwroot/lib` | License |
|---|---|---|---|
| Bootstrap (css + `bootstrap.bundle` js) | 5.3.9 | `bootstrap/dist/{css,js}` | MIT |
| jQuery | 3.7.1 | `jquery/dist` | MIT |
| jquery-validation | 1.22.1 | `jquery-validation/dist` | MIT |
| jquery-validation-unobtrusive | 4.0.0 | `jquery-validation-unobtrusive/dist` | Apache-2.0 |
| toastr | 2.1.4 | `toastr` | MIT |

`aspnet-signalr` was removed (unused).

In Development/Docker the local files are used. In Staging/Production `_Layout.cshtml`, `_ValidationScriptsPartial.cshtml` and `Admin/Index.cshtml` load Bootstrap, jQuery and jquery-validation from jsDelivr with Subresource Integrity (`integrity` + `crossorigin`) and `asp-fallback-*` to the local files. When bumping a library, update libman.json and recompute the SRI hashes: `curl -s <url> | openssl dgst -sha384 -binary | openssl base64 -A`.

## Bundling

`BuildBundlerMinifier` and `bundleconfig.json` were removed (the package is unmaintained). No `site.min.css` / `site.min.js` is produced; all environments serve the individual app CSS/JS files with `asp-append-version`, relying on response compression. SCSS is still compiled via `compilerconfig.json`. No new build tooling was introduced, so no new licenses apply.
