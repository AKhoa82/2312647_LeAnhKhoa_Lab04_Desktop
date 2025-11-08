namespace Lab_Basic_Command
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.flowLayoutPanelTables = new System.Windows.Forms.FlowLayoutPanel();
            this.contextMenuStripTable = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuDeleteTable = new System.Windows.Forms.ToolStripMenuItem();
            this.menuViewBills = new System.Windows.Forms.ToolStripMenuItem();
            this.menuViewLogs = new System.Windows.Forms.ToolStripMenuItem();
            this.menuViewCurrentBill = new System.Windows.Forms.ToolStripMenuItem();
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnReload = new System.Windows.Forms.Button();
            this.btnAddTable = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.contextMenuStripTable.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowLayoutPanelTables
            // 
            this.flowLayoutPanelTables.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanelTables.AutoScroll = true;
            this.flowLayoutPanelTables.BackColor = System.Drawing.Color.White;
            this.flowLayoutPanelTables.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanelTables.Location = new System.Drawing.Point(10, 60);
            this.flowLayoutPanelTables.Name = "flowLayoutPanelTables";
            this.flowLayoutPanelTables.Padding = new System.Windows.Forms.Padding(5);
            this.flowLayoutPanelTables.Size = new System.Drawing.Size(896, 491);
            this.flowLayoutPanelTables.TabIndex = 0;
            // 
            // contextMenuStripTable
            // 
            this.contextMenuStripTable.Font = new System.Drawing.Font("Times New Roman", 11F);
            this.contextMenuStripTable.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStripTable.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuDeleteTable,
            this.menuViewBills,
            this.menuViewLogs,
            this.menuViewCurrentBill});
            this.contextMenuStripTable.Name = "contextMenuStripTable";
            this.contextMenuStripTable.Size = new System.Drawing.Size(218, 92);
            // 
            // menuDeleteTable
            // 
            this.menuDeleteTable.Name = "menuDeleteTable";
            this.menuDeleteTable.Size = new System.Drawing.Size(217, 22);
            this.menuDeleteTable.Text = "Xóa bàn";
            this.menuDeleteTable.Click += new System.EventHandler(this.menuDeleteTable_Click);
            // 
            // menuViewBills
            // 
            this.menuViewBills.Name = "menuViewBills";
            this.menuViewBills.Size = new System.Drawing.Size(217, 22);
            this.menuViewBills.Text = "Xem danh mục hóa đơn";
            this.menuViewBills.Click += new System.EventHandler(this.menuViewBills_Click);
            // 
            // menuViewLogs
            // 
            this.menuViewLogs.Name = "menuViewLogs";
            this.menuViewLogs.Size = new System.Drawing.Size(217, 22);
            this.menuViewLogs.Text = "Xem nhật ký hóa đơn";
            this.menuViewLogs.Click += new System.EventHandler(this.menuViewLogs_Click);
            // 
            // menuViewCurrentBill
            // 
            this.menuViewCurrentBill.Name = "menuViewCurrentBill";
            this.menuViewCurrentBill.Size = new System.Drawing.Size(217, 22);
            this.menuViewCurrentBill.Text = "Xem hóa đơn hiện tại";
            this.menuViewCurrentBill.Click += new System.EventHandler(this.menuViewCurrentBill_Click);
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTop.Controls.Add(this.btnReload);
            this.panelTop.Controls.Add(this.btnAddTable);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(916, 50);
            this.panelTop.TabIndex = 1;
            // 
            // btnReload
            // 
            this.btnReload.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReload.BackColor = System.Drawing.Color.White;
            this.btnReload.Font = new System.Drawing.Font("Times New Roman", 11F);
            this.btnReload.ForeColor = System.Drawing.Color.Black;
            this.btnReload.Location = new System.Drawing.Point(787, 10);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(100, 30);
            this.btnReload.TabIndex = 3;
            this.btnReload.Text = "Tải lại";
            this.btnReload.UseVisualStyleBackColor = true;
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
            // 
            // btnAddTable
            // 
            this.btnAddTable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddTable.BackColor = System.Drawing.Color.White;
            this.btnAddTable.Font = new System.Drawing.Font("Times New Roman", 11F);
            this.btnAddTable.ForeColor = System.Drawing.Color.Black;
            this.btnAddTable.Location = new System.Drawing.Point(671, 9);
            this.btnAddTable.Name = "btnAddTable";
            this.btnAddTable.Size = new System.Drawing.Size(110, 30);
            this.btnAddTable.TabIndex = 1;
            this.btnAddTable.Text = "Thêm bàn";
            this.btnAddTable.UseVisualStyleBackColor = true;
            this.btnAddTable.Click += new System.EventHandler(this.btnAddTable_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Black;
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(189, 22);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Danh sách các bàn ăn";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(916, 561);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.flowLayoutPanelTables);
            this.Font = new System.Drawing.Font("Times New Roman", 11F);
            this.ForeColor = System.Drawing.Color.Black;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý bàn";
            this.contextMenuStripTable.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelTables;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripTable;
        private System.Windows.Forms.ToolStripMenuItem menuDeleteTable;
        private System.Windows.Forms.ToolStripMenuItem menuViewBills;
        private System.Windows.Forms.ToolStripMenuItem menuViewLogs;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnAddTable;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ToolStripMenuItem menuViewCurrentBill;
    }
}