# UUID Clipboard Monitor -- Notepad++ Plugin

A Notepad++ plugin that monitors the Windows clipboard for UUID strings and displays them in a dockable panel with both hyphenated string and decimal byte-array representations.

---

## Features

- **Automatic clipboard monitoring** -- detects UUIDs as soon as you copy text.
- **Dual display** -- each UUID shown as a standard string and as 16 comma-separated decimal bytes.
- **Sortable grid** -- click column headers to sort ascending, descending, or by insertion order.
- **Insert into document** -- double-click a UUID row to insert it at the cursor position.
- **History** -- keeps the last 50 detected UUIDs across sessions (persisted to INI file).
- **Keyboard shortcut** -- Ctrl+Shift+U to toggle the panel.

---

## Requirements

- Notepad++ v8.x+ (64-bit)
- Windows 10 or 11 (.NET Framework 4.8 is included by default)

---

## Building from Source

### Prerequisites

- Visual Studio 2022 (Community or higher)
  - Workload: **.NET desktop development**
- .NET Framework 4.8 targeting pack (included with VS 2022)

### Build Steps

1. Open `src/NppUUIDPlugin.sln` in Visual Studio 2022.

2. Select the build configuration:
   - **Release** / **x64** for 64-bit Notepad++.

3. Build the solution (Ctrl+Shift+B or Build > Build Solution).

4. The output DLL will be at:
   ```
   src\NppUUIDPlugin\bin\x64\Release\NppUUIDPlugin.dll
   ```

### Command-Line Build (alternative)

```powershell
& "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" `
    src\NppUUIDPlugin.sln `
    /p:Configuration=Release `
    /p:Platform=x64
```

---

## Installation

1. Close Notepad++ if it is running.

2. Copy `NppUUIDPlugin.dll` into the Notepad++ plugins folder:
   ```
   %ProgramFiles%\Notepad++\plugins\NppUUIDPlugin\NppUUIDPlugin.dll
   ```
   The DLL must be inside a subfolder whose name matches the DLL filename (without extension).

3. Launch Notepad++.

4. The plugin should appear under **Plugins > UUID Clipboard Monitor**.

---

## Usage

1. Open the panel via **Plugins > UUID Clipboard Monitor > Show/Hide Panel** (or press **Ctrl+Shift+U**).

2. Copy any text containing UUIDs to the clipboard. The panel will automatically detect and display them.

3. **Sort** -- click the "UUID" or "Bytes" column header to cycle through ascending, descending, and insertion order.

4. **Copy a value** -- select a cell and press Ctrl+C, or right-click > Copy.

5. **Insert into document** -- double-click a row to insert the UUID string at the current cursor position in the editor.

6. **Pause/Resume** -- use the Pause button on the panel or **Plugins > UUID Clipboard Monitor > Pause/Resume Monitoring**.

---

## Configuration

Settings and history are stored in:

```
%AppData%\Notepad++\plugins\config\NppUUIDPlugin.ini
```

| Setting | Values | Default |
|---------|--------|---------|
| MonitoringEnabled | 0 / 1 | 1 |
| PanelVisible | 0 / 1 | 1 |
| SortMode | Ascending / Descending / InsertOrder | InsertOrder |
| MaxHistory | 1-999 | 50 |

---

## Testing

### Unit Tests

The solution includes an `NppUUIDPlugin.Tests` project (xUnit) that covers UUID scanning, byte conversion, and INI persistence logic.

```powershell
dotnet test src\NppUUIDPlugin.Tests
```

Or use **Test > Run All Tests** in Visual Studio.

### Manual Testing

See the manual testing checklist in `Documents/requirements.md` (Section 7.2) for step-by-step UI and integration tests to perform inside Notepad++.

---

## Project Structure

```
Notepad++_UUID_plugin/
  Documents/
    requirements.md       -- Requirements specification
    README.md             -- This file
  src/
    NppUUIDPlugin.sln
    NppUUIDPlugin/
      Main.cs              -- Plugin entry point, menu commands
      ClipboardMonitor.cs  -- Clipboard listener logic
      UuidScanner.cs       -- Regex-based UUID extraction and byte conversion
      DockablePanel.cs     -- WinForms UserControl for the dockable panel
      SettingsManager.cs   -- INI file read/write for history and preferences
      PluginInfrastructure/ -- NppPlugin.NET boilerplate
    NppUUIDPlugin.Tests/
      UuidScannerTests.cs    -- Unit tests for UUID detection and byte conversion
      SettingsManagerTests.cs -- Unit tests for INI persistence
```

---

## License

Personal use.
