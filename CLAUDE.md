# 老虎機後端

個人學習專案，先只在自己的電腦上跑。後端是這個儲存庫，前端在 https://github.com/sroym/SlotMachineWeb （Angular）。
架構說明見 `SlotMachine架構筆記.md`，其中有些內容比程式碼超前（例如 `authGuard` 還沒做），以程式碼為準。

## 工作方式

- 使用繁體中文。先說明做法和原因，確認後才修改。
- 一次只做一項討論清楚的需求，改完附上驗證步驟和預期結果。
- 如實說明哪些有測過、哪些沒有。
- 提交前先跑測試。推送到 GitHub 前要先問。
- 儲存庫是公開的，密碼、金鑰和連線字串不得提交，也不要貼到對話裡。

## 階段與進度

1. **環境**：完成（2026-12-27）
2. **帳號**：後端完成（2026-12-28）。註冊、密碼雜湊、帳號不重複、起始餘額
3. **登入**：下一步。接上資料庫、登入過期處理、`authGuard`、登出，以及前端註冊頁
4. **餘額**：扣款和派彩一起成功或一起失敗，每筆變動留紀錄
5. **新玩法**：規則、賠率、回報率，內容還沒討論
6. **畫面**：滾輪動畫、遊戲紀錄、錯誤提示

環境、帳號、登入和餘額都和玩法無關，所以先做；畫面依新玩法重做，所以最後做。

## 已決定的事

| 決定 | 原因 |
|---|---|
| 只在本機跑，不做 Email 驗證和忘記密碼 | 先自己練習，之後要上線再擴充 |
| Docker 跑 SQL Server 2022，只開放 127.0.0.1:1433 | 換電腦可以重建，其他電腦連不進來 |
| 用 Dapper，不用 EF Core | 直接寫 SQL |
| 用 DbUp 更新資料庫，放在 `Infrastructure`，不另開專案 | 目前規模小，要上線再拆 |
| 資料庫密碼放 `.env`，JWT 金鑰和連線字串放 user-secrets | 不進 Git |
| 帳號 3–20 字，只收英文、數字、底線，不分大小寫 | 避免 Roy 和 roy 變成兩個帳號 |
| 密碼至少 8 個字元，不強制混合符號 | 規則簡單，先練習 |
| 起始餘額 1000，金額用整數 | 沿用原本寫死的數字，不處理小數 |
| 註冊成功後回登入頁，不自動登入 | 登入要到第 3 階段才接上資料庫 |

資料庫更新檔的規則見 `Infrastructure/Migrations/README.md`。

## 目前狀態

- 已有 `Users` 資料表和 `POST /Register`，可以註冊帳號。
- `SqlUserRepository` 的 `AddUser` 已實作，兩個查詢方法仍回傳 `null`，所以還不能登入。
- Spin 只改記憶體裡的餘額，沒有保存。

## 待處理

- 套件弱點警告（NU1902、NU1903）：`System.Security.Cryptography.Pkcs`、`Microsoft.OpenApi`、`Microsoft.AspNetCore.WebUtilities`
- 目前的賠率對玩家太有利，平均每押 100 拿回約 162，新玩法要重新計算
- 前端滾動時大多是空白：輪帶只有 6 格，卻會移動到 17 格高
- 欄位名稱不一致：後端回傳 `stopIndex`，前端讀 `stopIndexes`，能登入後 Spin 會出錯
- `/Login` 和 `/Slot` 會把一般例外的訊息直接回傳，可能洩漏內部錯誤
- Token 有效但玩家不存在時，`/Slot` 回 400 而不是 401

## 指令

在專案根目錄用 PowerShell 執行。

```powershell
docker compose up -d --wait     # 啟動資料庫
docker compose stop             # 停止資料庫，資料保留
dotnet test ReSlotGameTests     # 跑測試，先用 Ctrl+C 停掉 API
dotnet run --project ReDomainAPI --launch-profile http   # http://localhost:5141/swagger
```

不要執行 `docker compose down -v`，會刪除資料庫的資料。

## 換新電腦時

1. 安裝 .NET 10 SDK 和 Docker Desktop（WSL 2）。
2. 把 `.env.example` 複製成 `.env`，填入密碼。
3. 設定 user-secrets，兩個項目都要有：
   - `JwtSettings:SecretKey`：隨機產生，至少 32 bytes
   - `ConnectionStrings:SlotMachine`：資料庫名稱 `SlotMachine`，密碼和 `.env` 相同
4. 啟動資料庫，再啟動 API。資料庫會自動建立。
