# UUID Clipboard Monitor -- Notepad++ Plugin Requirements

**Version:** 1.0 Draft
**Date:** 2026-03-30

---

## 1. Overview

A Notepad++ plugin that continuously monitors the Windows clipboard. When clipboard content changes, the plugin scans the text for UUID strings and displays any found UUIDs in a dockable panel within Notepad++. Each UUID is shown in both its standard hyphenated string form and as a list of 16 decimal byte values.

---

## 2. Technology Stack

- **Language:** C# (.NET Framework 4.8)
- **Plugin Template:** NppPlugin.NET (https://github.com/npp-plugins/NppPlugin.NET)
- **Target:** Notepad++ v8.x+, 64-bit
- **Build Tool:** Visual Studio 2022 Community / MSBuild 17.x

---

## 3. Functional Requirements

### FR-1: Clipboard Monitoring

| ID    | Requirement |
|-------|-------------|
| FR-1.1 | The plugin shall monitor the Windows clipboard for changes while Notepad++ is running. |
| FR-1.2 | Monitoring shall start automatically when Notepad++ launches (with the plugin installed). |
| FR-1.3 | The user shall be able to pause/resume monitoring via the plugin menu or a button on the dockable panel. |
| FR-1.4 | Implementation shall use `AddClipboardFormatListener` / `WM_CLIPBOARDUPDATE` (event-driven, not polling). |

### FR-2: UUID Detection

| ID    | Requirement |
|-------|-------------|
| FR-2.1 | When clipboard text content changes, the plugin shall scan the full text for UUID strings. |
| FR-2.2 | Only the standard RFC 4122 hyphenated format shall be matched: `xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx` (8-4-4-4-12 hex characters, case-insensitive). |
| FR-2.3 | Regex pattern: `[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}` |
| FR-2.4 | UUIDs without hyphens (32 contiguous hex chars) are not matched. |
| FR-2.5 | The plugin shall detect all UUIDs in the clipboard text, not just the first one. |
| FR-2.6 | Duplicate UUIDs within the same clipboard content shall be reported only once. |

### FR-3: Dockable Panel Display

| ID    | Requirement |
|-------|-------------|
| FR-3.1 | The plugin shall provide a dockable panel. Default dock position: **right**. |
| FR-3.2 | The panel shall contain a status bar area and a UUID grid. |

**Status bar:**

| ID    | Requirement |
|-------|-------------|
| FR-3.3 | Display a status indicator: monitoring active or paused. |
| FR-3.4 | Display a timestamp of when the clipboard was last scanned. |

**UUID grid (DataGridView):**

| ID    | Requirement |
|-------|-------------|
| FR-3.5 | The grid shall have 2 columns: **UUID** (hyphenated hex string) and **Bytes** (16 decimal uint8 values, comma-separated). |
| FR-3.6 | Each row represents one unique UUID found in the clipboard content. |
| FR-3.7 | Clicking a column header shall cycle through three sort modes: Ascending, Descending, Insert order (most recently detected at top, which is the default). |
| FR-3.8 | Selecting a cell and pressing Ctrl+C (or right-click > Copy) shall copy that cell's text to the clipboard. |
| FR-3.9 | Double-clicking a row (or right-click > "Insert into document") shall insert the UUID string representation (hyphenated format only, never the byte array) at the current cursor position in the active Notepad++ editor. |
| FR-3.10 | The grid shall show "No UUIDs found" when the clipboard contains no UUIDs, or "Clipboard is empty or non-text" when applicable. |

### FR-4: UUID History

| ID    | Requirement |
|-------|-------------|
| FR-4.1 | The plugin shall maintain a rolling history of previously detected UUIDs (last 50 entries). |
| FR-4.2 | History shall be persisted to an INI file in the Notepad++ plugin config folder: `%AppData%\Notepad++\plugins\config\NppUUIDPlugin.ini`. |
| FR-4.3 | The INI file shall also store user preferences: monitoring on/off state, panel visibility, sort preference. |
| FR-4.4 | History entries shall be loaded on startup and saved on each new detection and on Notepad++ shutdown. |

### FR-5: Plugin Menu Integration

| ID    | Requirement |
|-------|-------------|
| FR-5.1 | The plugin shall add a menu under **Plugins > UUID Clipboard Monitor**. |
| FR-5.2 | Menu item: **Show/Hide Panel** -- toggles dockable panel visibility. Keyboard shortcut: **Ctrl+Shift+U**. |
| FR-5.3 | Menu item: **Pause/Resume Monitoring** -- toggles clipboard monitoring. |
| FR-5.4 | Menu item: **About** -- shows plugin version and description. |

---

## 4. Non-Functional Requirements

### NFR-1: Performance

| ID     | Requirement |
|--------|-------------|
| NFR-1.1 | Clipboard scanning shall complete in under 50 ms for typical clipboard content (up to 1 MB of text). |
| NFR-1.2 | The plugin shall not noticeably impact Notepad++ startup time or responsiveness. |

### NFR-2: Resource Usage

| ID     | Requirement |
|--------|-------------|
| NFR-2.1 | No background threads for polling; use event-driven clipboard notifications only. |
| NFR-2.2 | Minimal memory footprint; the panel stores only the current set of found UUIDs plus the rolling history. |

### NFR-3: Compatibility

| ID     | Requirement |
|--------|-------------|
| NFR-3.1 | Target Notepad++ v8.x+ (64-bit). |
| NFR-3.2 | Target .NET Framework 4.8 (ships with Windows 10/11). |

### NFR-4: Error Handling

| ID     | Requirement |
|--------|-------------|
| NFR-4.1 | If the clipboard is locked by another application, the plugin shall retry briefly and then silently skip that event. |
| NFR-4.2 | The plugin shall not crash Notepad++ under any circumstance; all exceptions shall be caught and logged. |

---

## 5. User Interface Mockup

```
+-------------------------------------------------------------------------+
|  UUID Clipboard Monitor                              [Pause] [x]       |
+-------------------------------------------------------------------------+
|  Status: Monitoring active        Last scanned: 2026-03-30 10:15:23    |
+-------------------------------------------------------------------------+
|  UUID  [v]                       | Bytes  [v]                          |
+----------------------------------+--------------------------------------+
|  550e8400-e29b-41d4-a716-44...   | 85, 14, 132, 0, 226, 155, 65, ...  |
|  6ba7b810-9dad-11d1-80b4-00...   | 107, 167, 184, 16, 157, 173, ...   |
|                                  |                                     |
+----------------------------------+--------------------------------------+
|  Found 2 UUID(s)                          Sort: Insert order (newest)  |
+-------------------------------------------------------------------------+
```

- `[v]` = clickable column header to cycle sort: Ascending / Descending / Insert order.
- Columns are resizable; full text visible via tooltip or by widening the column.
- Select a cell + Ctrl+C to copy its content.
- Double-click a row to insert the UUID string into the active document.

---

## 6. INI File Format

```ini
[Settings]
MonitoringEnabled=1
PanelVisible=1
SortMode=InsertOrder
MaxHistory=50

[History]
Count=3
UUID1=550e8400-e29b-41d4-a716-446655440000
UUID2=6ba7b810-9dad-11d1-80b4-00c04fd430c8
UUID3=f47ac10b-58cc-4372-a567-0e02b2c3d479
```

---

## 7. Testing

### 7.1 Unit Tests (automated)

A separate test project (`NppUUIDPlugin.Tests`) using xUnit, included in the same solution.

| Test Area | Key Cases |
|-----------|-----------|
| **UuidScanner** | Single UUID in text; multiple UUIDs; duplicates collapsed; no UUIDs returns empty; mixed-case matching; UUID embedded in larger hex string; partial/invalid UUIDs rejected. |
| **Byte conversion** | Known UUID to expected 16-byte decimal array; all-zero UUID (`00000000-0000-0000-0000-000000000000` -> `0, 0, ..., 0`); all-FF UUID (`ffffffff-ffff-ffff-ffff-ffffffffffff` -> `255, 255, ..., 255`). |
| **SettingsManager** | Write then read preferences round-trip; write then read history round-trip; handle missing INI file gracefully; handle corrupted INI entries gracefully; respect MaxHistory limit. |

Run via:

```powershell
dotnet test src\NppUUIDPlugin.Tests
```

### 7.2 Manual Testing Checklist

Perform after loading the built DLL into Notepad++.

| # | Test | Expected Result |
|---|------|-----------------|
| 1 | Launch Notepad++ with plugin installed. | Plugin menu appears under Plugins > UUID Clipboard Monitor. |
| 2 | Plugins > UUID Clipboard Monitor > Show/Hide Panel. | Dockable panel appears on the right. |
| 3 | Press Ctrl+Shift+U. | Panel toggles visibility. |
| 4 | Copy text containing one UUID to clipboard. | Panel shows 1 row: UUID string + byte values. |
| 5 | Copy text containing 3 UUIDs (one duplicated). | Panel shows 2 rows (duplicate collapsed). |
| 6 | Copy text with no UUIDs. | Panel shows "No UUIDs found". |
| 7 | Copy a non-text item (e.g., an image). | Panel shows "Clipboard is empty or non-text". |
| 8 | Click "UUID" column header repeatedly. | Sort cycles: ascending -> descending -> insert order. |
| 9 | Select a cell, press Ctrl+C. | Cell text is copied to clipboard. |
| 10 | Double-click a UUID row. | UUID string is inserted at cursor position in the editor. |
| 11 | Click Pause, then copy text with UUID. | Panel does NOT update while paused. |
| 12 | Click Resume, then copy text with UUID. | Panel resumes updating. |
| 13 | Close and reopen Notepad++. | History UUIDs reload from INI; preferences (monitoring state, panel visibility, sort mode) persist. |
| 14 | Accumulate > 50 UUIDs over multiple copies. | Oldest history entries are dropped; only last 50 are retained. |

---

## 8. Deliverables

- `Documents/requirements.md` -- This document.
- `Documents/README.md` -- Build instructions, installation guide, and usage notes.
- Visual Studio solution with the C# plugin project and test project under `src/`.
- The compiled DLL ready to deploy into Notepad++'s plugins folder.

---

## 9. Project Structure

```
Notepad++_UUID_plugin/
  Documents/
    requirements.md
    README.md
  src/
    NppUUIDPlugin.sln
    NppUUIDPlugin/
      Main.cs                -- Plugin entry point, menu commands
      ClipboardMonitor.cs    -- Clipboard listener logic
      UuidScanner.cs         -- Regex-based UUID extraction and byte conversion
      DockablePanel.cs       -- WinForms UserControl for the dockable panel
      SettingsManager.cs     -- INI file read/write for history and preferences
      PluginInfrastructure/  -- NppPlugin.NET boilerplate
    NppUUIDPlugin.Tests/
      UuidScannerTests.cs    -- Unit tests for UUID detection and byte conversion
      SettingsManagerTests.cs -- Unit tests for INI persistence
```
