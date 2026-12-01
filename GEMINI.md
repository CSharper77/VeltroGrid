# VeltroGrid Project Rules

## Cross-Browser Verification (Chrome & Firefox)

Every UI, CSS, layout, or interactive change made in this project **must be tested and verified in both Chrome and Firefox** before concluding the task.

### Required Checks
1. **Chrome**: Verify rendering, layout, scrollbars, interactivity, and console errors using the `browser` subagent (Chrome DevTools).
2. **Firefox**: Verify the exact same scenarios in Mozilla Firefox (`C:\Program Files\Mozilla Firefox\firefox.exe`) using headless WebDriver BiDi (`--headless --no-remote --profile <temp> --remote-debugging-port=<port>` with `MOZ_REMOTE_ALLOW_SYSTEM_ACCESS=1` and `acceptInsecureCerts: true`, inspecting DOM/layout metrics and screenshots).
3. **Cache & Static Assets**: Always test with cache disabled / hard reload (`ignoreCache: true` in Chrome, `browser.cache.disk.enable = false` / `browser.cache.memory.enable = false` in Firefox), and remind the user to restart/rebuild or hard-refresh (`Ctrl+Shift+R`) if Visual Studio is holding a running instance with stale build-time static asset ETags.
4. **Parity**: Do not report a fix as complete until both Chrome and Firefox exhibit the expected layout and behavior with zero console/runtime errors.
