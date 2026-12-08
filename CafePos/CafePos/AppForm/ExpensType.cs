using System.Data;
using CafePos.Models;

namespace CafePos.AppForm
{
    public partial class ExpensType : UserControl
    {
        private int Id { get; set; }
        private string SpName { get; set; }
        public ExpensType()
        {
            InitializeComponent();
        }

        private void ExpensType_Load(object sender, EventArgs e)
        {
            buttonSave.Hide();
            buttonUpdate.Hide();
            buttonClear.Hide();
            textBoxSearch.Hide();
            labelCount.Hide();
            SpName = "SpExpensType";
            Common.ConfigureGrid(dataGridView);
            Reset();
        }

        private async void Reset()
        {
            DataTable dataTable = await Common.GetDataTable(SpName);
            dataGridView.DataSource = dataTable;


            if (dataGridView.Columns.Contains("Id"))
                dataGridView.Columns["Id"].Visible = false;

            Common.SetButtonName(button1, null, button3);

            textBoxName.Text = "";
            textSearchBox.Text = "";
            Id = 0;
            UpdateCount(dataTable.DefaultView.Count);
            }
        private void UpdateCount(int Count)
        {
         label1.Text = Count == 1 ? "1 Record" : $"{Count} Records";
        }
        private void textSearchBox_TextChanged(object sender, EventArgs e)
        {
            if (dataGridView.DataSource is not DataTable dataTable)
                return;

            string searchText = textSearchBox.Text.Trim().Replace("'", "''");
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
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBoxName.Text != string.Empty)
            {
                if (Id > 0)
                    GetExecuteNonQuery("Update");
                else
                    GetExecuteNonQuery("Save");
            }
            else
                MessageBox.Show("Enter Expens Type", "Warning", MessageBoxButtons.OK);
        }
        private void GetExecuteNonQuery(string _Action)
        {
            try
            {
                var id = StoredProcedure.CreateParameter("@id", Id.ToString(), "int");
                var Name = StoredProcedure.CreateParameter("@Name", textBoxName.Text, "string");
                var Action = StoredProcedure.CreateParameter("@Action", _Action, "string");
                if (_Action == "Save")
                    StoredProcedure.GetExecuteNonQuery("SpExpensType", Action, Name);
                else if (_Action == "Update")
                    StoredProcedure.GetExecuteNonQuery("SpExpensType", Action, id, Name);


                Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView.CurrentRow == null)
                    return;

                dataGridView.CurrentRow.Selected = true;
                Id = Convert.ToInt16(dataGridView.CurrentRow.Cells[0].Value.ToString());
                textBoxName.Text = dataGridView.CurrentRow.Cells[2].Value.ToString();
                Common.SetButtonName(null, button1, button3);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Id = Convert.ToInt16(dataGridView.CurrentRow.Cells[0].Value.ToString());
            if (Id > 0)
            {
                Common.DeleteRow(SpName, Id);
                Reset();
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Reset();
        }

        #region No Need Code
        private void textBoxName_TextChanged(object sender, EventArgs e)
        {

        }

        private void panelGrid_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
        private void panelGrid_Paint_1(object sender, PaintEventArgs e)
        {

        }

        #endregion

        private void panelForm_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}