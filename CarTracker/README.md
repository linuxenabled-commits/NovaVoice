# Car Tracker

Single-file, phone-friendly web app for tracking cars from Carvana, CarMax, Autotrader, etc.

- Open `index.html` in a browser (no build step). Data is saved in the browser's localStorage.
- Per car: listing link, year/make/model/trim, mileage, price, down payment, APR, term, status, notes.
- Monthly payment is calculated automatically.
- Filter by search, status, site, max price, max mileage, min year; sort; save named filters.
- Backup: export/import JSON from the **Backup** button.

Ideas for later: paste-a-link autofill, price-drop history/alerts, desktop wrapper (Tauri/Electron/WebView2).
