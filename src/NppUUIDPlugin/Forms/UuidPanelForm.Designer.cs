namespace NppUUIDPlugin.Forms
{
    partial class UuidPanelForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblMonitoring;
        private System.Windows.Forms.Label lblLastScanned;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblSortInfo;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.DataGridView dgvUuids;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUuid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBytes;
        private System.Windows.Forms.Panel panelStatus;
        private System.Windows.Forms.Panel panelFooter;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelStatus = new System.Windows.Forms.Panel();
            this.lblMonitoring = new System.Windows.Forms.Label();
            this.lblLastScanned = new System.Windows.Forms.Label();
            this.btnPause = new System.Windows.Forms.Button();
            this.dgvUuids = new System.Windows.Forms.DataGridView();
            this.colUuid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBytes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblSortInfo = new System.Windows.Forms.Label();

            this.panelStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUuids)).BeginInit();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();

            // panelStatus
            this.panelStatus.Controls.Add(this.btnPause);
            this.panelStatus.Controls.Add(this.lblLastScanned);
            this.panelStatus.Controls.Add(this.lblMonitoring);
            this.panelStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelStatus.Height = 50;
            this.panelStatus.Padding = new System.Windows.Forms.Padding(4);

            // lblMonitoring
            this.lblMonitoring.AutoSize = true;
            this.lblMonitoring.Location = new System.Drawing.Point(4, 4);
            this.lblMonitoring.Text = "Status: Monitoring active";
            this.lblMonitoring.Font = new System.Drawing.Font("Segoe UI", 8.5F);

            // lblLastScanned
            this.lblLastScanned.AutoSize = true;
            this.lblLastScanned.Location = new System.Drawing.Point(4, 24);
            this.lblLastScanned.Text = "Last scanned: --";
            this.lblLastScanned.Font = new System.Drawing.Font("Segoe UI", 8.5F);

            // btnPause
            this.btnPause.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnPause.Location = new System.Drawing.Point(220, 8);
            this.btnPause.Size = new System.Drawing.Size(65, 28);
            this.btnPause.Text = "Pause";
            this.btnPause.UseVisualStyleBackColor = true;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);

            // dgvUuids
            this.dgvUuids.AllowUserToAddRows = false;
            this.dgvUuids.AllowUserToDeleteRows = false;
            this.dgvUuids.AllowUserToResizeRows = false;
            this.dgvUuids.ReadOnly = true;
            this.dgvUuids.RowHeadersVisible = false;
            this.dgvUuids.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvUuids.MultiSelect = false;
            this.dgvUuids.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUuids.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUuids.ColumnHeadersDefaultCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvUuids.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colUuid,
                this.colBytes
            });
            this.dgvUuids.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvUuids_ColumnHeaderMouseClick);
            this.dgvUuids.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUuids_CellDoubleClick);
            this.dgvUuids.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvUuids_CellMouseClick);

            // colUuid
            this.colUuid.HeaderText = "UUID";
            this.colUuid.Name = "colUuid";
            this.colUuid.FillWeight = 50;
            this.colUuid.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;

            // colBytes
            this.colBytes.HeaderText = "Bytes";
            this.colBytes.Name = "colBytes";
            this.colBytes.FillWeight = 50;
            this.colBytes.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;

            // panelFooter
            this.panelFooter.Controls.Add(this.lblSortInfo);
            this.panelFooter.Controls.Add(this.lblStatus);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Height = 24;
            this.panelFooter.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(4, 2);
            this.lblStatus.Text = "Ready";
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8F);

            // lblSortInfo
            this.lblSortInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblSortInfo.AutoSize = true;
            this.lblSortInfo.Location = new System.Drawing.Point(150, 2);
            this.lblSortInfo.Text = "Sort: Insert order (newest)";
            this.lblSortInfo.Font = new System.Drawing.Font("Segoe UI", 8F);

            // UuidPanelForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(300, 400);
            this.Controls.Add(this.dgvUuids);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelStatus);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "UuidPanelForm";
            this.Text = "UUID Clipboard Monitor";

            this.panelStatus.ResumeLayout(false);
            this.panelStatus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUuids)).EndInit();
            this.panelFooter.ResumeLayout(false);
            this.panelFooter.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
