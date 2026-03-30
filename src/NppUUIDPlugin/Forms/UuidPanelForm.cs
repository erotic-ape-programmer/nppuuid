using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Kbg.NppPluginNET;
using Kbg.NppPluginNET.PluginInfrastructure;

namespace NppUUIDPlugin.Forms
{
    public partial class UuidPanelForm : Form
    {
        private readonly ClipboardMonitor _clipboardMonitor;
        private List<UuidEntry> _currentEntries = new List<UuidEntry>();
        private SortMode _sortMode = SortMode.InsertOrder;
        private int _sortColumnIndex = -1;

        public ClipboardMonitor ClipboardMonitor => _clipboardMonitor;

        public UuidPanelForm()
        {
            InitializeComponent();
            _clipboardMonitor = new ClipboardMonitor();
            _clipboardMonitor.ClipboardTextChanged += OnClipboardTextChanged;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            _clipboardMonitor.Register(this.Handle);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            _clipboardMonitor.Unregister();
            base.OnHandleDestroyed(e);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == ClipboardMonitor.WM_CLIPBOARDUPDATE)
            {
                _clipboardMonitor.ProcessClipboardUpdate();
            }
            base.WndProc(ref m);
        }

        private void OnClipboardTextChanged(string text)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(OnClipboardTextChanged), text);
                return;
            }

            lblLastScanned.Text = "Last scanned: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            if (text == null)
            {
                _currentEntries.Clear();
                UpdateGrid();
                lblStatus.Text = "Clipboard is empty or non-text";
                return;
            }

            var entries = UuidScanner.Scan(text);
            if (entries.Count == 0)
            {
                _currentEntries.Clear();
                UpdateGrid();
                lblStatus.Text = "No UUIDs found";
                return;
            }

            _currentEntries = entries;
            lblStatus.Text = $"Found {entries.Count} UUID(s)";
            UpdateGrid();
        }

        private void UpdateGrid()
        {
            dgvUuids.Rows.Clear();

            var sorted = ApplySort(_currentEntries);
            foreach (var entry in sorted)
            {
                dgvUuids.Rows.Add(entry.UuidString, entry.BytesString);
            }
        }

        private IEnumerable<UuidEntry> ApplySort(List<UuidEntry> entries)
        {
            switch (_sortMode)
            {
                case SortMode.Ascending:
                    return _sortColumnIndex == 1
                        ? entries.OrderBy(e => e.BytesString)
                        : entries.OrderBy(e => e.UuidString);
                case SortMode.Descending:
                    return _sortColumnIndex == 1
                        ? entries.OrderByDescending(e => e.BytesString)
                        : entries.OrderByDescending(e => e.UuidString);
                default:
                    return entries;
            }
        }

        private void dgvUuids_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (_sortColumnIndex == e.ColumnIndex)
            {
                _sortMode = (SortMode)(((int)_sortMode + 1) % 3);
            }
            else
            {
                _sortColumnIndex = e.ColumnIndex;
                _sortMode = SortMode.Ascending;
            }

            string sortLabel;
            switch (_sortMode)
            {
                case SortMode.Ascending: sortLabel = "Ascending"; break;
                case SortMode.Descending: sortLabel = "Descending"; break;
                default: sortLabel = "Insert order (newest)"; break;
            }
            lblSortInfo.Text = "Sort: " + sortLabel;

            UpdateGrid();
        }

        private void dgvUuids_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvUuids.Rows.Count)
                return;

            string uuid = dgvUuids.Rows[e.RowIndex].Cells[0].Value?.ToString();
            if (string.IsNullOrEmpty(uuid))
                return;

            try
            {
                IntPtr sciHandle = PluginBase.GetCurrentScintilla();
                var editor = new ScintillaGateway(sciHandle);
                editor.ReplaceSel(uuid);
            }
            catch
            {
                // Silently handle if Scintilla is unavailable
            }
        }

        private void dgvUuids_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || e.RowIndex < 0)
                return;

            dgvUuids.ClearSelection();
            dgvUuids.Rows[e.RowIndex].Cells[e.ColumnIndex].Selected = true;

            var menu = new ContextMenuStrip();
            menu.Items.Add("Copy", null, (s, ev) =>
            {
                string val = dgvUuids.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString();
                if (!string.IsNullOrEmpty(val))
                    Clipboard.SetText(val);
            });
            menu.Items.Add("Insert into document", null, (s, ev) =>
            {
                string uuid = dgvUuids.Rows[e.RowIndex].Cells[0].Value?.ToString();
                if (!string.IsNullOrEmpty(uuid))
                {
                    try
                    {
                        IntPtr sciHandle = PluginBase.GetCurrentScintilla();
                        var editor = new ScintillaGateway(sciHandle);
                        editor.ReplaceSel(uuid);
                    }
                    catch { }
                }
            });
            menu.Show(dgvUuids, dgvUuids.PointToClient(Cursor.Position));
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            _clipboardMonitor.TogglePause();
            btnPause.Text = _clipboardMonitor.IsPaused ? "Resume" : "Pause";
            lblMonitoring.Text = _clipboardMonitor.IsPaused
                ? "Status: Paused"
                : "Status: Monitoring active";
        }

        public void LoadEntries(List<UuidEntry> entries)
        {
            _currentEntries = entries;
            UpdateGrid();
            lblStatus.Text = $"Found {entries.Count} UUID(s)";
        }
    }

    public enum SortMode
    {
        InsertOrder = 0,
        Ascending = 1,
        Descending = 2
    }
}
