using System.Data;
using CafePos.Models;

namespace CafePos.AppForm
{
    public partial class Table : UserControl
    {
        private int GetId { get; set; }
        private string SPName { get; set; }
        public Table()
        {
            InitializeComponent();
        }
        private void Table_Load(object sender, EventArgs e)
        {
            SPName = "SpTables";
            Common.ConfigureGrid(dataGridView1);
            Reset();
            buttonClear.Location = new Point(1130, 42);

        }
        private async void Reset()
        {
            Common.SetButtonName(buttonSave, null, buttonClear);
            DataTable dataTable = await Common.GetDataTable(SPName);
            dataGridView1.DataSource = dataTable;

            if (dataGridView1.Columns.Contains("Id"))
                dataGridView1.Columns["Id"].Visible = false;

            dataGridView1.ClearSelection();

            GetId = 0;
            textBoxName.Text = "";
            textBoxSearch.Text = "";

            UpdateCount(dataTable.Rows.Count);

        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (textBoxName.Text != string.Empty)
            {
                if (GetId > 0) 
                    GetExecuteNonQuery("Update");
                else
                GetExecuteNonQuery("Save");
            }
            else
                MessageBox.Show("Enter Table Name", "Warning", MessageBoxButtons.OK);
        }

        private void buttonClear_Click(object sender, EventArgs e)=>Reset();

        private void UpdateCount(int count)
        {
            labelCount.Text = count == 1 ? "1 UNIT" : $"{count} UNITS";
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            if (dataGridView1.DataSource is not DataTable dataTable)
            {
                return;
            }

            string searchText = textBoxSearch.Text.Trim().Replace("'", "''");
            if (string.IsNullOrEmpty(searchText))
            {
                dataTable.DefaultView.RowFilter = string.Empty;
            }
            else
            {
                string[] nameColumns = dataTable.Columns.Cast<DataColumn>()
                    .Where(column => column.DataType == typeof(string))
                    .Select(column => column.ColumnName)
                    .ToArray();

                dataTable.DefaultView.RowFilter = nameColumns.Length == 0
                    ? string.Empty
                    : string.Join(" OR ", nameColumns.Select(column =>
                        $"CONVERT([{column}], 'System.String') LIKE '%{searchText}%'"));
            }

            UpdateCount(dataTable.DefaultView.Count);

        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure  to update this recore?", "Message", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (textBoxName.Text != string.Empty)

                    GetExecuteNonQuery("Update");
                else
                    MessageBox.Show("Please enter table name");
            }
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                GetId = Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value.ToString());
                dataGridView1.CurrentRow.Selected = true;
                textBoxName.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
                Common.SetButtonName(null, buttonSave, buttonClear);

            }
            catch (Exception)
            {
                goto End;
            }
        End:;
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to delete this recore?", "Message", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                GetId = Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value.ToString());
                if (GetId > 0)
                {
                    Common.DeleteRow(SPName, GetId);
                    Reset();
                }
            }
        }

        private void GetExecuteNonQuery(string _Action)
        {
            try
            {
                var id = StoredProcedure.CreateParameter("@Id", GetId.ToString(), "int");
                var Name = StoredProcedure.CreateParameter("@Name", textBoxName.Text, "string");
                var Action = StoredProcedure.CreateParameter("@Action", _Action, "string");
                if (_Action == "Save")
                    StoredProcedure.GetExecuteNonQuery("SpTables", Action, Name);
                else if (_Action == "Update")
                    StoredProcedure.GetExecuteNonQuery("SpTables", id, Action, Name);

                Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please select a record to " + _Action, "Warning" + ex.Message);
            }
        }

        private void panelForm_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
