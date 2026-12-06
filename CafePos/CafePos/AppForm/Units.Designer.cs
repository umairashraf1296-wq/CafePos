namespace CafePos.AppForm
{
    partial class Units
    {
        private System.ComponentModel.IContainer components = null;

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
            components = new System.ComponentModel.Container();
            updateToolStripMenuItem = new ToolStripMenuItem();
            deleteToolStripMenuItem = new ToolStripMenuItem();
            contextMenuStrip1 = new ContextMenuStrip(components);
            panelGrid = new Panel();
            dataGridViewUnits = new DataGridView();
            textBoxSearch = new TextBox();
            labelCount = new Label();
            labelUnits = new Label();
            panelForm = new Panel();
            buttonClear = new Button();
            buttonSave = new Button();
            textBoxName = new TextBox();
            labelName = new Label();
            panelContent = new Panel();
            contextMenuStrip1.SuspendLayout();
            panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUnits).BeginInit();
            panelForm.SuspendLayout();
            panelContent.SuspendLayout();
            SuspendLayout();
            // 
            // updateToolStripMenuItem
            // 
            updateToolStripMenuItem.Name = "updateToolStripMenuItem";
            updateToolStripMenuItem.Size = new Size(210, 24);
            updateToolStripMenuItem.Text = "Edit ";
            updateToolStripMenuItem.Click += updateToolStripMenuItem_Click;
            // 
            // deleteToolStripMenuItem
            // 
            deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            deleteToolStripMenuItem.Size = new Size(210, 24);
            deleteToolStripMenuItem.Text = "Delete";
            deleteToolStripMenuItem.Click += deleteToolStripMenuItem_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { updateToolStripMenuItem, deleteToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(211, 80);
            // 
            // panelGrid
            // 
            panelGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelGrid.BackColor = Color.White;
            panelGrid.BorderStyle = BorderStyle.FixedSingle;
            panelGrid.Controls.Add(labelUnits);
            panelGrid.Controls.Add(labelCount);
            panelGrid.Controls.Add(textBoxSearch);
            panelGrid.Controls.Add(dataGridViewUnits);
            panelGrid.Location = new Point(24, 154);
            panelGrid.Name = "panelGrid";
            panelGrid.Size = new Size(1518, 643);
            panelGrid.TabIndex = 1;
            panelGrid.Paint += panelGrid_Paint;
            // 
            // dataGridViewUnits
            // 
            dataGridViewUnits.AllowUserToAddRows = false;
            dataGridViewUnits.AllowUserToDeleteRows = false;
            dataGridViewUnits.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewUnits.BackgroundColor = Color.White;
            dataGridViewUnits.BorderStyle = BorderStyle.None;
            dataGridViewUnits.ColumnHeadersHeight = 42;
            dataGridViewUnits.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewUnits.ContextMenuStrip = contextMenuStrip1;
            dataGridViewUnits.Location = new Point(18, 58);
            dataGridViewUnits.MultiSelect = false;
            dataGridViewUnits.Name = "dataGridViewUnits";
            dataGridViewUnits.ReadOnly = true;
            dataGridViewUnits.RowHeadersVisible = false;
            dataGridViewUnits.RowHeadersWidth = 51;
            dataGridViewUnits.RowTemplate.Height = 38;
            dataGridViewUnits.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewUnits.Size = new Size(1477, 566);
            dataGridViewUnits.TabIndex = 3;
            dataGridViewUnits.CellContentClick += dataGridViewUnits_CellContentClick;
            dataGridViewUnits.SelectionChanged += dataGridViewUnits_SelectionChanged;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textBoxSearch.BorderStyle = BorderStyle.FixedSingle;
            textBoxSearch.Font = new Font("Segoe UI", 10F);
            textBoxSearch.Location = new Point(1290, 16);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(205, 30);
            textBoxSearch.TabIndex = 2;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            // 
            // labelCount
            // 
            labelCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelCount.ForeColor = Color.FromArgb(107, 114, 128);
            labelCount.Location = new Point(1120, 20);
            labelCount.Name = "labelCount";
            labelCount.Size = new Size(165, 24);
            labelCount.TabIndex = 1;
            labelCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelUnits
            // 
            labelUnits.AutoSize = true;
            labelUnits.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelUnits.ForeColor = Color.FromArgb(31, 41, 55);
            labelUnits.Location = new Point(-1, 13);
            labelUnits.Name = "labelUnits";
            labelUnits.Size = new Size(105, 28);
            labelUnits.TabIndex = 0;
            labelUnits.Text = "UNIT LIST";
            // 
            // panelForm
            // 
            panelForm.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelForm.BackColor = Color.White;
            panelForm.BorderStyle = BorderStyle.FixedSingle;
            panelForm.Controls.Add(labelName);
            panelForm.Controls.Add(textBoxName);
            panelForm.Controls.Add(buttonSave);
            panelForm.Controls.Add(buttonClear);
            panelForm.Location = new Point(24, 24);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(1518, 116);
            panelForm.TabIndex = 0;
            panelForm.Paint += panelForm_Paint;
            // 
            // buttonClear
            // 
            buttonClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonClear.BackColor = Color.FromArgb(229, 231, 235);
            buttonClear.FlatAppearance.BorderSize = 0;
            buttonClear.FlatStyle = FlatStyle.Flat;
            buttonClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            buttonClear.ForeColor = Color.FromArgb(55, 65, 81);
            buttonClear.Location = new Point(1126, 42);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(130, 38);
            buttonClear.TabIndex = 3;
            buttonClear.Text = "CLEAR";
            buttonClear.UseVisualStyleBackColor = false;
            buttonClear.Click += buttonClear_Click;
            // 
            // buttonSave
            // 
            buttonSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSave.BackColor = Color.FromArgb(22, 163, 74);
            buttonSave.FlatAppearance.BorderSize = 0;
            buttonSave.FlatStyle = FlatStyle.Flat;
            buttonSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            buttonSave.ForeColor = Color.White;
            buttonSave.Location = new Point(990, 42);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(130, 38);
            buttonSave.TabIndex = 1;
            buttonSave.Text = "ADD UNIT";
            buttonSave.UseVisualStyleBackColor = false;
            buttonSave.Click += buttonSave_Click;
            // 
            // textBoxName
            // 
            textBoxName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxName.BorderStyle = BorderStyle.FixedSingle;
            textBoxName.Font = new Font("Segoe UI", 12F);
            textBoxName.Location = new Point(20, 42);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(950, 34);
            textBoxName.TabIndex = 0;
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelName.ForeColor = Color.FromArgb(55, 65, 81);
            labelName.Location = new Point(20, 14);
            labelName.Name = "labelName";
            labelName.Size = new Size(105, 23);
            labelName.TabIndex = 0;
            labelName.Text = "UNIT NAME";
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.FromArgb(243, 244, 246);
            panelContent.Controls.Add(panelForm);
            panelContent.Controls.Add(panelGrid);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(0, 0);
            panelContent.Name = "panelContent";
            panelContent.Padding = new Padding(24);
            panelContent.Size = new Size(1566, 823);
            panelContent.TabIndex = 1;
            panelContent.Paint += panelContent_Paint_1;
            // 
            // Units
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            Controls.Add(panelContent);
            Name = "Units";
            Size = new Size(1566, 823);
            Load += Units_Load;
            contextMenuStrip1.ResumeLayout(false);
            panelGrid.ResumeLayout(false);
            panelGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUnits).EndInit();
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            panelContent.ResumeLayout(false);
            ResumeLayout(false);
        }
        private ToolStripMenuItem updateToolStripMenuItem;
        private ToolStripMenuItem deleteToolStripMenuItem;
        private ContextMenuStrip contextMenuStrip1;
        private Panel panelGrid;
        private Label labelUnits;
        private Label labelCount;
        private TextBox textBoxSearch;
        private DataGridView dataGridViewUnits;
        private Panel panelForm;
        private Label labelName;
        private TextBox textBoxName;
        private Button buttonSave;
        private Button buttonClear;
        private Panel panelContent;
    }
}
