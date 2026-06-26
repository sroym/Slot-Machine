# SlotMachine 架構筆記

[TOC]

---

## 專案簡介

個人 TDD 學習專案，用老虎機遊戲實作 Clean Architecture。

- **後端**：C# / ASP.NET Core + Clean Architecture + Dapper + SQL Server
- **前端**：Angular（Standalone + Zoneless）
- **測試**：xUnit + Moq（後端）、Jasmine（前端）
- **GitHub**：
  - 後端：https://github.com/sroym/Slot-Machine
  - 前端：https://github.com/sroym/SlotGameWeb

---

## Clean Architecture 分層

### 🌐 API 層（ReDomainAPI）

| 檔案 | 職責 |
|------|------|
| `LoginController` | `POST /Login` → 驗證帳密，回傳 JWT Token |
| `SlotController` | `POST /Slot` → 執行一次 Spin |
| `UserController` | `GET /User` → 取得目前登入的使用者資訊 |
| `UserMiddleware` | 從 JWT Claims 解析 username，查出 User 放進 `HttpContext.Items` |
| `Program.cs` | 註冊服務、Middleware 管線設定 |

### 📦 Application 層

**Services**

| 服務 | 職責 |
|------|------|
| `LoginApplicationService` | 驗證帳密 → 產生 JWT Token |
| `GetUserService` | 從 `HttpContext` 取出 User |
| `SpinService` | 從 `HttpContext` 取出 User → 執行 Spin |

**Exceptions**

- `NotFoundUserException`
- `InvalidCredentialsException`

### 🏛️ Domain 層

**核心**

| 類別 | 職責 |
|------|------|
| `User` | Spin 執行、餘額管理 |
| `SlotMachine` | `Calculate()`、`GetScreen()` |
| `JwtService` | `GenerateToken()`、`ValidateToken()` |

**Gateway 介面**

- `UserRepositoryGateway`
  - `FindFromUsername(string username)`
  - `FindFromUsernameAndPassword(string username, string password)`

**Domain Exceptions**

- `InsufficientFundsException`
- `InvalidBetException`

### 🗄️ Infrastructure 層

| 類別 | 職責 |
|------|------|
| `SqlUserRepository` | 實作 `UserRepositoryGateway`（接 Dapper + SQL Server） |

---

## 架構圖

```mermaid
flowchart TB
  subgraph API["🌐 ReDomainAPI"]
    LC["LoginController\nPOST /Login → 200/401"]
    SC["SlotController\nPOST /Slot → 200/400"]
    UC["UserController\nGET /User → 200/401"]
    MW["UserMiddleware\n從 Claims 找 User → HttpContext"]
    PG["Program.cs\n註冊服務 / Middleware 管線"]
  end

  subgraph APP["📦 Application"]
    subgraph EXC["Exceptions"]
      NFUE["NotFoundUserException"]
      ICE["InvalidCredentialsException"]
    end
    subgraph SVC["Services"]
      LAS["LoginApplicationService\n驗證帳密 → Token"]
      GUS["GetUserService\n從 HttpContext 取 User"]
      SS["SpinService\n從 HttpContext 取 User → Spin"]
    end
  end

  subgraph DOM["🏛️ Domain"]
    subgraph CORE["核心"]
      U["User\nSpin / 餘額管理"]
      SM["SlotMachine\nCalculate / GetScreen"]
      JWT["JwtService\nGenerateToken / ValidateToken"]
    end
    subgraph GW["Gateway 介面"]
      URG["UserRepositoryGateway\nFindFromUsername\nFindFromUsernameAndPassword"]
    end
    subgraph DEXC["Domain Exceptions"]
      IFE["InsufficientFundsException"]
      IBE["InvalidBetException"]
    end
  end

  subgraph INFRA["🗄️ Infrastructure"]
    SUR["SqlUserRepository\n實作 UserRepositoryGateway"]
  end

  LC --> LAS
  SC --> SS
  UC --> GUS
  MW --> URG

  LAS --> URG
  LAS --> ICE
  GUS --> NFUE
  SS --> NFUE
  U --> IFE
  U --> IBE

  SUR -.->|實作| URG
  LAS -->|uses| JWT
```

---

## 依賴方向原則

```
API → Application → Domain ← Infrastructure
```

- 外層依賴內層，內層不知道外層存在
- Infrastructure 透過實作 Domain 的 Gateway 介面，達成依賴倒置

---

## Angular 前端架構

| 檔案 | 職責 |
|------|------|
| `LoginComponent` | 登入頁，呼叫 `AuthService` |
| `SlotComponent` | 老虎機畫面，顯示滾輪動畫 |
| `AuthService` | 儲存 JWT Token（memory + localStorage） |
| `authInterceptor` | 自動附加 Bearer Token，401 時跳回登入頁 |
| `authGuard` | 未登入時禁止進入 /slot |
| `environment.ts` | 集中管理 API URL |

---

## 目前進度

- [x] Angular 登入流程（JWT interceptor、login flow）
- [x] 滾輪動畫（固定 reel strip、CSS translateY）
- [x] Clean Architecture 後端重構（Application layer、UserMiddleware）
- [x] Moq 測試（Services、Controllers）
- [x] Docker 學習（SQL Server container + volume）
- [ ] Dapper 接上真實 SQL Server
- [ ] SlotMachine `docker-compose.yml`

// 確認可以再終端機上更新筆記