# CBT（繁中服移植版）

Croizat's Bundle of Tweaks，專門自動化各種瑣碎小事的功能合集，每一項都可以單獨開關。在插件清單中的內部名稱是 Automaton。

這是 [Jaksuhn/ffxiv-bundleoftweaks](https://github.com/Jaksuhn/ffxiv-bundleoftweaks) 的非官方移植版，供繁體中文版 FFXIV 使用。所有插件的安裝方式和說明請看[插件總覽](https://github.com/lilasrepo/DalamudPlugins#readme)。

## 功能

- FATE 工具組、古武追蹤、成就追蹤
- 點擊移動、自動跟隨、自動搭乘別人的坐騎
- 自動排隊、任務開始或結束時自動執行動作
- 立即登出、GM 警示、自動合併物品
- 多開工具：管理同一台電腦上的多個遊戲

## 安裝

1. 在遊戲內輸入 `/xlsettings`，切到「實驗性功能」分頁。
2. 在「自訂插件存放庫」貼上下面的網址，按 **+**，再儲存。

   ```
   https://raw.githubusercontent.com/lilasrepo/DalamudPlugins/main/pluginmaster.json
   ```

3. 輸入 `/xlplugins`，搜尋 **CBT** 並安裝。

## 使用方式

輸入 `/cbt` 開啟視窗，勾選想用的功能。

| 指令 | 說明 |
|---|---|
| `/cbt` | 開啟主視窗 |
| `/dwd` | 開啟 FATE 工具組 |
| `/gtf` | 前往地圖旗標 |
| `/tpf` | 傳送到離旗標最近的以太之光 |
| `/autofollow` | 跟隨目前選取的目標 |

**注意**：除了 `/cbt`，其他指令都要先在視窗中啟用對應的功能才能使用。

## 繁中版差異

- 沒有「自動重新登入」功能，也不能用 `/norender` 關閉 3D 渲染。
- 「即時更換介面主題」不會立即套用。

## 問題回報

請到 [DalamudPlugins 的 Issues](https://github.com/lilasrepo/DalamudPlugins/issues) 回報，**不要回報給原作者**。

## 原作者與授權

- 原作者：croizat
- 原始 repo：[Jaksuhn/ffxiv-bundleoftweaks](https://github.com/Jaksuhn/ffxiv-bundleoftweaks)
- 授權依原始 repo 為準，著作權屬於原作者。
- 使用第三方插件可能違反遊戲規範，請自行評估並承擔風險。

---

**English**: Unofficial port of [Jaksuhn/ffxiv-bundleoftweaks](https://github.com/Jaksuhn/ffxiv-bundleoftweaks) for the Traditional Chinese FFXIV client. All original work belongs to its authors. Please report problems with this port [here](https://github.com/lilasrepo/DalamudPlugins/issues), not to the original authors.
