namespace CafePos.AppForm
{
    partial class SalesReport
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
            panelGrid = new Panel();
            labellist = new Label();
            label6 = new Label();
            label4 = new TextBox();
            labelCount = new Label();
            textSearchBox = new TextBox();
            dataGridView = new DataGridView();
            panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            //
            // panelGrid
            //
            panelGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelGrid.BackColor = Color.White;
            panelGrid.BorderStyle = BorderStyle.FixedSingle;
            panelGrid.Controls.Add(labellist);
            panelGrid.Controls.Add(label6);
            panelGrid.Controls.Add(label4);
            panelGrid.Controls.Add(labelCount);
            panelGrid.Controls.Add(textSearchBox);
            panelGrid.Controls.Add(dataGridView);
            panelGrid.Location = new Point(24, 24);
            panelGrid.Name = "panelGrid";
            panelGrid.Size = new Size(1518, 775);
            panelGrid.TabIndex = 0;
            //
            // labellist
            //
            labellist.AutoSize = true;
            labellist.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labellist.ForeColor = Color.FromArgb(31, 41, 55);
            labellist.Location = new Point(18, 16);
            labellist.Name = "labellist";
            labellist.Size = new Size(174, 28);
            labellist.TabIndex = 0;
            labellist.Text = "MONTHLY SALES REPORT";
            //
            // label6
            //
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(107, 114, 128);
            label6.Location = new Point(475, 20);
            label6.Name = "label6";
            label6.Size = new Size(150, 24);
            label6.TabIndex = 1;
            label6.Text = "TOTAL NET SALES";
            label6.TextAlign = ContentAlignment.MiddleRight;
            //
            // label4
            //
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label4.BackColor = Color.FromArgb(239, 246, 255);
            label4.BorderStyle = BorderStyle.FixedSingle;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(30, 64, 175);
            label4.Location = new Point(637, 14);
            label4.Name = "label4";
            label4.ReadOnly = true;
            label4.Size = new Size(260, 34);
            label4.TabIndex = 2;
            label4.TextAlign = HorizontalAlignment.Right;
            //
            // labelCount
            //
            labelCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelCount.ForeColor = Color.FromArgb(107, 114, 128);
            labelCount.Location = new Point(970, 20);
            labelCount.Name = "labelCount";
            labelCount.Size = new Size(290, 24);
            labelCount.TabIndex = 3;
            labelCount.TextAlign = ContentAlignment.MiddleRight;
            //
            // textSearchBox
            //
            textSearchBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textSearchBox.BackColor = Color.White;
            textSearchBox.BorderStyle = BorderStyle.FixedSingle;
            textSearchBox.Font = new Font("Segoe UI", 10F);
            textSearchBox.ForeColor = Color.FromArgb(17, 24, 39);
            textSearchBox.Location = new Point(1280, 16);
            textSearchBox.Name = "textSearchBox";
            textSearchBox.PlaceholderText = "Search month...";
            textSearchBox.Size = new Size(205, 30);
            textSearchBox.TabIndex = 4;
            textSearchBox.TextChanged += textSearchBox_TextChanged;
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
            dataGridView.Location = new Point(18, 62);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.ReadOnly = true;
            dataGridView.RowHeadersVisible = false;
            dataGridView.RowHeadersWidth = 51;
            dataGridView.RowTemplate.Height = 38;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new Size(1479, 680);
            dataGridView.TabIndex = 5;
            //
            // SalesReport
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            Controls.Add(panelGrid);
            Name = "SalesReport";
            Size = new Size(1566, 823);
            Load += SalesReport_Load;
            panelGrid.ResumeLayout(false);
            panelGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
        }

        private Panel panelGrid;
        private Label labellist;
        private Label labelCount;
        private TextBox textSearchBox;
        private DataGridView dataGridView;
        private TextBox label4;
        private Label label6;
    }
}
