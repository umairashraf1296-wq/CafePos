namespace CafePos.AppForm
{
    partial class SupplierLedgerControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelForm = new Panel();
            comboBox1 = new ComboBox();
            labelName = new Label();
            buttonSave = new Button();
            buttonClear = new Button();
            panelGrid = new Panel();
            labelList = new Label();
            labelCount = new Label();
            textBoxSearch = new TextBox();
            dataGridView = new DataGridView();
            button1 = new Button();
            panelForm.SuspendLayout();
            panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // panelForm
            // 
            panelForm.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelForm.BackColor = Color.White;
            panelForm.BorderStyle = BorderStyle.FixedSingle;
            panelForm.Controls.Add(button1);
            panelForm.Controls.Add(comboBox1);
            panelForm.Controls.Add(labelName);
            panelForm.Controls.Add(buttonSave);
            panelForm.Controls.Add(buttonClear);
            panelForm.Location = new Point(18, 14);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(1638, 116);
            panelForm.TabIndex = 2;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(14, 50);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(1320, 28);
            comboBox1.TabIndex = 4;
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
            // buttonSave
            // 
            buttonSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonSave.BackColor = Color.FromArgb(22, 163, 74);
            buttonSave.FlatAppearance.BorderSize = 0;
            buttonSave.FlatStyle = FlatStyle.Flat;
            buttonSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            buttonSave.ForeColor = Color.White;
            buttonSave.Location = new Point(2426, 42);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(130, 38);
            buttonSave.TabIndex = 1;
            buttonSave.Text = "ADD UNIT";
            buttonSave.UseVisualStyleBackColor = false;
            // 
            // buttonClear
            // 
            buttonClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonClear.BackColor = Color.FromArgb(229, 231, 235);
            buttonClear.FlatAppearance.BorderSize = 0;
            buttonClear.FlatStyle = FlatStyle.Flat;
            buttonClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            buttonClear.ForeColor = Color.FromArgb(55, 65, 81);
            buttonClear.Location = new Point(2562, 42);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(130, 38);
            buttonClear.TabIndex = 3;
            buttonClear.Text = "CLEAR";
            buttonClear.UseVisualStyleBackColor = false;
            // 
            // panelGrid
            // 
            panelGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelGrid.BackColor = Color.White;
            panelGrid.BorderStyle = BorderStyle.FixedSingle;
            panelGrid.Controls.Add(labelList);
            panelGrid.Controls.Add(labelCount);
            panelGrid.Controls.Add(textBoxSearch);
            panelGrid.Controls.Add(dataGridView);
            panelGrid.Location = new Point(18, 136);
            panelGrid.Name = "panelGrid";
            panelGrid.Size = new Size(1638, 647);
            panelGrid.TabIndex = 3;
            // 
            // labelList
            // 
            labelList.AutoSize = true;
            labelList.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelList.ForeColor = Color.FromArgb(31, 41, 55);
            labelList.Location = new Point(20, 13);
            labelList.Name = "labelList";
            labelList.Size = new Size(105, 28);
            labelList.TabIndex = 0;
            labelList.Text = "UNIT LIST";
            // 
            // labelCount
            // 
            labelCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelCount.ForeColor = Color.FromArgb(107, 114, 128);
            labelCount.Location = new Point(2556, 20);
            labelCount.Name = "labelCount";
            labelCount.Size = new Size(165, 24);
            labelCount.TabIndex = 1;
            labelCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textBoxSearch.BorderStyle = BorderStyle.FixedSingle;
            textBoxSearch.Font = new Font("Segoe UI", 10F);
            textBoxSearch.Location = new Point(2726, 16);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(205, 30);
            textBoxSearch.TabIndex = 2;
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView.BackgroundColor = Color.White;
            dataGridView.BorderStyle = BorderStyle.None;
            dataGridView.ColumnHeadersHeight = 42;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView.Location = new Point(20, 62);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersVisible = false;
            dataGridView.RowHeadersWidth = 51;
            dataGridView.RowTemplate.Height = 38;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new Size(1591, 533);
            dataGridView.TabIndex = 3;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.BackColor = Color.FromArgb(229, 231, 235);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button1.ForeColor = Color.FromArgb(55, 65, 81);
            button1.Location = new Point(1367, 43);
            button1.Name = "button1";
            button1.Size = new Size(130, 38);
            button1.TabIndex = 5;
            button1.Text = "CLEAR";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // SupplierLedgerControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelForm);
            Controls.Add(panelGrid);
            Name = "SupplierLedgerControl";
            Size = new Size(1689, 812);
            Load += SupplierLedgerControl_Load;
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            panelGrid.ResumeLayout(false);
            panelGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelForm;
        private Label labelName;
        private Button buttonSave;
        private Button buttonClear;
        private Panel panelGrid;
        private Label labelList;
        private Label labelCount;
        private TextBox textBoxSearch;
        private DataGridView dataGridView;
        private ComboBox comboBox1;
        private Button button1;
    }
}
