# Unity 6 與 GitHub 版本管理期中作業

## 一、專案基本資料

- 專案名稱：DCD2026-ball
- Unity 版本：6000.3.17f1
- 開發環境：Windows 11
- 程式編輯器：JetBrains Rider
- 版本管理工具：Git、GitHub
- GitHub Repository：https://github.com/sz982-web/DCD2026-ball

## 二、作業目的

本次期中作業主要是學習建立 Unity 專案，以及使用 Git 和 GitHub 進行版本管理，了解如何將本機專案上傳到雲端保存。

## 三、操作過程

### 1. 建立 Unity 專案

首先開啟 Unity Hub，使用 Unity 6000.3.17f1 建立專案，並透過 Unity Editor 開啟，確認專案能正常載入。

### 2. 整理專案資料夾

將 Unity 專案與課程提供的資料夾架構整合，確認 Assets、Packages、ProjectSettings 等重要資料夾存在。

### 3. 設定 .gitignore

使用 .gitignore 排除 Unity 自動產生、不需要上傳的檔案，例如 Library、Temp、Obj 和 Logs，避免將暫存資料加入版本管理。

### 4. 使用 Git 進行版本管理

透過 JetBrains Rider 的 Git 功能檢查檔案變更，選取需要提交的檔案，輸入 Commit Message 並完成 Commit。

### 5. 上傳 GitHub

使用 Push 功能將本機提交的內容上傳到 GitHub，接著在 GitHub 網頁重新整理，確認最新的提交紀錄與檔案已成功同步。

## 四、Git 重要觀念

### Commit

Commit 是將目前的檔案修改記錄在本機 Git 版本歷史中，方便之後追蹤修改內容。

### Push

Push 是將本機已經 Commit 的紀錄上傳到遠端 GitHub Repository。

### Pull

Pull 是從遠端 Repository 取得最新的變更，並整合到本機分支，讓本機專案與遠端進度保持同步。

## 五、學習心得

這次作業讓我第一次比較完整地操作 Unity 專案與 GitHub 版本管理。

一開始對 GitHub 網頁和 Rider 裡的 Git 功能不太熟悉，也不清楚 Commit 和 Push 的差別。在實際操作後，我了解 Commit 是先在本機保存修改紀錄，而 Push 才是將修改上傳到 GitHub。

我也學到 Unity 專案不是所有資料夾都需要上傳，必須透過 .gitignore 排除暫存檔案。

透過這次練習，我對 Unity 專案管理和 GitHub 的基本操作有了更清楚的認識，未來製作其他 Unity 專案時，也能使用版本管理保存開發紀錄。

## 六、作業成果

已完成 Unity 專案建立、GitHub Repository 建立、Git Commit 與 Push，並能在 GitHub 網頁查看專案檔案與提交紀錄。

專案網址：https://github.com/sz982-web/DCD2026-ball
