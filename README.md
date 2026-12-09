# 2026 WPF 選課系統

## ver1

### 專案簡介
這是一個使用 C# 與 WPF (Windows Presentation Foundation) 開發的桌面版學生選課系統（命名空間：`_2026_WpfApp5`）。本版本（ver1）已完成資料模型建置、主視窗介面排版，以及預設學生、教師與課程資料的初始化載入[cite: 1, 2, 3, 4, 5, 6]。

---

### 專案檔案架構

| 檔案名稱 | 說明 |
| :--- | :--- |
| `MainWindow.xaml` | 主視窗 UI 介面設計，包含學生下拉選單、課程分類分頁（依教師分類 / 所有課程）、操作按鈕（選課 / 退選 / 存檔）、已選課程清單及狀態列[cite: 2]。 |
| `MainWindow.xaml.cs` | 主視窗後端邏輯，負責初始化預設的學生、教師與課程資料，並將資料繫結至畫面元件[cite: 3]。 |
| `Student.cs` | 學生資料模型，包含學號（`StudentID`）與姓名（`StudentName`），並覆寫 `ToString()` 以供下拉選單顯示[cite: 5]。 |
| `Teacher.cs` | 教師資料模型，包含教師姓名（`TeacherName`）與該教師的授課清單（`TeachingCourses`）[cite: 6]。 |
| `Course.cs` | 課程資料模型，包含課程名稱（`CourseName`）、必選修類別（`Type`）、學分數（`Point`）、開課班級（`OpeningClass`）及授課教師（`Tutor`）[cite: 1]。 |
| `Record.cs` | 選課紀錄模型，用於關聯所選學生（`SelectedStudent`）與所選課程（`SelectedCourse`）[cite: 4]。 |

---

### 目前功能與預設資料

* **學生資料（`StudentComboBox`）**：啟動時自動載入 3 位預設學生（陳小明、王小明、吳小明）並預設選取第一位[cite: 3]。
* **教師與課程資料（`CourseListBox`）**：內建 3 位教師（陳定宏、李育強、林怡君）及共 9 門必修課程，目前已完成「所有課程」列表的資料繫結[cite: 3]。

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
| 林怡君 | 作業系統 | 資工二丙 | 3 | 必修 |[cite: 3]

---

### 後續開發待辦（TODO）

- [ ] **以教師分類課程（`TeacherTreeView`）**：設定階層式資料範本（`HierarchicalDataTemplate`）以樹狀結構顯示各教師及其授課清單[cite: 2, 3, 6]。
- [ ] **課程顯示格式**：為 `Course.cs` 覆寫 `ToString()` 或設定 `DataTemplate`，讓「所有課程」列表能完整顯示課名、教師與學分（目前未覆寫會顯示類別名稱 `_2026_WpfApp5.Course`）[cite: 1, 2, 3]。
- [ ] **選課 / 退選功能**：實作 `AddCourseButton` 與 `DeleteCourseButton` 點擊事件，將選課紀錄加入 `records` 並顯示於右側 `ListView`[cite: 2, 3, 4]。
- [ ] **存檔與狀態提示**：實作 `SaveCourseButton` 匯出選課結果（如 JSON 或 CSV），並透過底部 `StatusTextBlock` 顯示操作訊息[cite: 2]。