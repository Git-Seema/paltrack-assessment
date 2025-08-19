# Frontend (Angular 18 + DevExtreme)

Angular app for the demo: **Login → JWT → DevExtreme DataGrid (server paging/sorting, client grouping) → Excel export**.

---

## ✅ Prerequisites

- Node.js **18+** (LTS recommended)
- Angular CLI: `npm i -g @angular/cli`

---

## 🚀 Quick Start (Development)

```bash
cd frontend
npm install
npm run start
# open http://localhost:4200
```

This starts the Angular dev server **with the proxy**, so requests to `/api/*` are forwarded to your .NET API.

---

## 🔗 Connect to the API (choose ONE)

### Option A — Use the dev **proxy** (recommended for local dev)

`frontend/proxy.conf.json`:

```json
{
  "/api": {
    "target": "https://localhost:53308",
    "secure": false,
    "changeOrigin": true,
    "logLevel": "debug"
  }
}
```

> "email": "demo@demo.com", "password": "Demo@123"
> Replace **53308** with your API's HTTPS port (check the API's `launchSettings.json`).

`package.json` scripts:

```json
{
  "scripts": {
    "start": "ng serve --proxy-config proxy.conf.json",
    "build": "ng build --configuration production"
  }
}
```

Your services/components can then call **relative** URLs like `/api/auth/login` or `/api/records/load` (no CORS headaches).

---

### Option B — Call the API **directly** (no proxy)

Set the full base URL in your service (example `src/app/records.service.ts`):

```ts
@Injectable({ providedIn: 'root' })
export class RecordsService {
  private base = 'https://localhost:53308/api/records'; // full URL to API
  constructor(private http: HttpClient) {}
  load(loadOptions: any) {
    return this.http.post<any>(`${this.base}/load`, loadOptions);
  }
}
```

When calling cross-origin in dev, enable **CORS** in the API.

---

## 🔐 Authentication

- Login posts to **`/api/auth/login`**.
- On success, the JWT is stored in **`localStorage`** under: `paltrack.jwt`.
- API calls include the token in the **Authorization** header (`Bearer <token>`). If you use an `HttpInterceptor`, it can attach the header automatically.

> If you don’t have an interceptor yet, add one (e.g. `src/app/auth.interceptor.ts`) that reads the token from `localStorage` and sets `Authorization` for `/api/*` requests.

---

## 📊 Data Grid

- Component: `src/app/records-grid.component.ts`
- Data source: `CustomStore` → POSTs to **`/api/records/load`**
- Features enabled: **sorting**, **paging**, **search**, **header filter**, **group panel + grouping** (client-side), **export to Excel**

**Excel export**

- Uses `exceljs` + DevExtreme `exportDataGrid`.
- **Save File** dialog via the native File System Access API (`showSaveFilePicker`) in Chrome/Edge.
- Fallback to **FileSaver** in other browsers.

---

## 🧱 Project Structure (key parts)

```
frontend/
 ├─ src/app/
 │   ├─ login.component.ts            # Login form (email/password validation)
 │   ├─ records-grid.component.ts     # DevExtreme DataGrid + export
 │   ├─ records.service.ts            # /api/records calls
 │   ├─ auth.service.ts               # /api/auth/login + token storage
 │   ├─ shared/models/                # Interfaces (e.g., LoadRequest)
 │   └─ app.routes.ts                 # Routes (/login, /grid)
 ├─ proxy.conf.json                   # Dev proxy to API
 ├─ angular.json                      # Angular workspace config
 ├─ package.json                      # Scripts & deps
 └─ tsconfig.json
```

---

## 🏗️ Build (Production)

```bash
npm run build
```

Output goes to `dist/<app-name>/browser/`.

If you want the API to serve the Angular build:

1. Copy `dist/<app-name>/browser/*` to **`backend/Api/wwwroot/`**
2. Ensure the API has:
   ```csharp
   app.UseDefaultFiles();
   app.UseStaticFiles();
   ```
3. Run the API and browse the API base URL.

---

## 🧪 Testing & Linting

```bash
# unit tests (if configured)
ng test

# lint (if configured)
ng lint
```

---

## 🛠️ Troubleshooting

- **CORS errors in dev** → use the proxy (`npm run start`) or enable CORS in the API.
- **401 Unauthorized** → ensure you logged in and `paltrack.jwt` exists; token must be sent with requests.
- **Pager buttons disappear** → backend must return `totalCount` (set `RequireTotalCount = true` when using DevExtreme `DataSourceLoader` on the API).
- **Grouping errors (E1037)** → keep `remoteOperations.grouping = false` so grouping runs client-side unless your API returns grouped structures.

---

## 📜 License

MIT (or your choice)
