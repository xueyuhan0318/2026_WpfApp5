# 2026 WPF 選課系統

## ver1

### 專案簡介
這是一個使用 C# 與 WPF (Windows Presentation Foundation) 開發的桌面版學生選課系統（命名空間：`_2026_WpfApp5`）。本版本（ver1）已完成資料模型建置、主視窗介面排版，以及預設學生、教師與課程資料的初始化載入

### 專案檔案架構

| 檔案名稱 | 說明 |
| :--- | :--- |
| `MainWindow.xaml` | 主視窗 UI 介面設計，包含學生下拉選單、課程分類分頁（依教師分類 / 所有課程）、操作按鈕（選課 / 退選 / 存檔）、已選課程清單及狀態列。 |
| `MainWindow.xaml.cs` | 主視窗後端邏輯，負責初始化預設的學生、教師與課程資料，並將資料繫結至畫面元件。 |
| `Student.cs` | 學生資料模型，包含學號（`StudentID`）與姓名（`StudentName`），並覆寫 `ToString()` 以供下拉選單顯示。 |
| `Teacher.cs` | 教師資料模型，包含教師姓名（`TeacherName`）與該教師的授課清單（`TeachingCourses`）。 |
| `Course.cs` | 課程資料模型，包含課程名稱（`CourseName`）、必選修類別（`Type`）、學分數（`Point`）、開課班級（`OpeningClass`）及授課教師（`Tutor`）。 |
| `Record.cs` | 選課紀錄模型，用於關聯所選學生（`SelectedStudent`）與所選課程（`SelectedCourse`）。 |

### 內建預設資料

* **學生資料（`StudentComboBox`）**：啟動時自動載入 3 位預設學生（`5B3G0001 陳小明`、`5B3G0002 王小明`、`5B3G0003 吳小明`）並預設選取第一位。
* **教師與課程資料（`CourseListBox`）**：內建 3 位教師及共 9 門必修課程，完成「所有課程」列表的基礎資料繫結。

| 授課教師 | 課程名稱 | 開課班級 | 學分數 | 類別 |
| :--- | :--- | :--- | :---: | :---: |
| 陳定宏 | 視窗程式設計 | 五專三甲 | 2 | 必修 |
| 陳定宏 | 資料結構 | 資工二丙 | 3 | 必修 |
| 陳定宏 | 計算機程式 | 資工一丙 | 3 | 必修 |
| 李育強 | 普通數學 | 教育學程 | 2 | 必修 |
| 李育強 | 微積分 | 資工二丙 | 3 | 必修 |
| 李育強 | 線性代數 | 資工二丙 | 3 | 必修 |
| 林怡君 | 程式設計 | 資工一丙 | 3 | 必修 |
| 林怡君 | 資料庫系統 | 資工二丙 | 3 | 必修 |
| 林怡君 | 作業系統 | 資工二丙 | 3 | 必修 |

---

## ver2

### 版本更新重點
* **視窗版面擴充**：視窗標題更新為 `2026WPF選課系統 ver2`，解析度調整為 `1200 x 800` 以容納更完整的課程與選課資訊。
* **樹狀課程分類 (`TeacherTreeView`)**：透過 `HierarchicalDataTemplate` 與 `DataTemplate` 綁定教師與授課清單，支援展開檢視各教師的開課數量與詳細課程資訊（含 `/teacher.png` 與 `/course.png` 圖示）。
* **課程清單視覺化 (`CourseListBox`)**：為「所有課程」分頁建立雙行式 `DataTemplate`，清楚呈現授課教師、開課班級、課程名稱、必選修類別與學分數。
* **即時狀態列回饋 (`StatusTextBlock`)**：選取學生、教師或課程時，底部狀態列會即時顯示當前選取項目。
* **核心選課功能與防呆機制 (`AddCourseButton`)**：
  * 支援從「以教師分類課程」或「所有課程」中挑選課程並加入右側選課清單（`RecordListView`）。
  * 在 `Record.cs` 中實作 `Equals` 方法比對學號與課程名稱，避免同一位學生重複選修相同課程；若未選取學生/課程或重複選課，會跳出錯誤提示視窗（`MessageBox`）。
* **選課紀錄表格 (`RecordListView`)**：右側清單升級為 `GridView` 表格，分欄顯示「學號、姓名、課程名稱、開課班級、類別、學分」。

---

## ver3

### 版本更新重點
* **視窗標題更新**：主視窗標題更新為 `2026WPF選課系統 ver3`。
* **選課紀錄選取與狀態顯示 (`RecordListView_SelectionChanged`)**：點擊右側 `RecordListView` 中的選課紀錄時，會記錄當前選取項目（`selectedRecord`），並於底部狀態列即時顯示「`已選擇紀錄: [學生姓名] - [課程名稱]`」。
* **退選功能 (`DeleteCourseButton_Click`)**：
  * 實作「退選」按鈕點擊事件，可將已選取的選課紀錄從 `records` 清單中移除並即時刷新右側表格。
  * 若尚未選取任何紀錄即點擊退選，會跳出錯誤提示視窗（`MessageBox`：「請先選擇要刪除的紀錄！」）。
* **JSON 檔案匯出存檔 (`SaveCourseButton_Click`)**：
  * 透過 `SaveFileDialog` 提供存檔對話框（預設副檔名為 `.json`，標題為「儲存課程紀錄」）。
  * 使用 `System.Text.Json` 序列化所有選課紀錄，並設定 `UnicodeRanges.All`（確保中文字元正常輸出不轉碼）、`WriteIndented = true`（格式化縮排）以及 `ReferenceHandler.IgnoreCycles`（避免 `Teacher` 與 `Course` 雙向關聯造成循環參考例外）。