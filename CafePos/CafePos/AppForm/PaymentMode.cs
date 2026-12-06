using System.Data;
using CafePos.Models;

namespace CafePos.AppForm
{
    public partial class PaymentMode : UserControl
    {
        private int Id { get; set; }
        private string SpName { get; set; }
        public PaymentMode()
        {
            InitializeComponent();
            SpName = "SpPaymentMode";
            Common.ConfigureGrid(dataGridView);
            Reset();
        }
        private void PaymentMode_Load(object sender, EventArgs e)
        {

        }
        private async void Reset()
        {
            DataTable dataTable = await Common.GetDataTable(SpName);
            dataGridView.ClearSelection();
            dataGridView.Refresh();
            dataGridView.DataSource = dataTable;

            if (dataGridView.Columns.Contains("Id"))
                dataGridView.Columns["Id"].Visible = false;
            Common.SetButtonName(buttonSave, null, buttonClear);

            Id = 0;
            textBoxName.Text = "";
            textBoxSearch.Text = "";
            UpdateCount(dataTable.Rows.Count);
        }
        private void UpdateCount(int count)
        {
            labelCount.Text = count == 1 ? "1" : $"{count} ";
        }



        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Delete this unit?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                Id = Convert.ToInt16(dataGridView.CurrentRow.Cells[0].Value.ToString());
                if (Id > 0)
                {
                    Common.DeleteRow(SpName, Id);
                    Reset();
                }
            }
        }


        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (textBoxName.Text != string.Empty)
            {
                if (Id > 0)
                    GetExecuteNonQuery("Update");
                else
                    GetExecuteNonQuery("Save");
            }
            else
                MessageBox.Show("Enter Payment Mode", "Warning", MessageBoxButtons.OK);
        }
        private void GetExecuteNonQuery(string _Action)
        {
            try
            {
                var id = StoredProcedure.CreateParameter("@id", Id.ToString(), "int");
                var Name = StoredProcedure.CreateParameter("@Name", textBoxName.Text, "string");
                var Action = StoredProcedure.CreateParameter("@Action", _Action, "string");
                if (_Action == "Save")
                    StoredProcedure.GetExecuteNonQuery(SpName, Action, Name);
                else if (_Action == "Update")
                    StoredProcedure.GetExecuteNonQuery(SpName, Action, id, Name);
                Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonClear_Click(object sender, EventArgs e) => Reset();
        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
                return;

            dataGridView.CurrentRow.Selected = true;
            Id = Convert.ToInt32(dataGridView.CurrentRow.Cells[0].Value.ToString());
            textBoxName.Text = dataGridView.CurrentRow.Cells[2].Value.ToString();
            Common.SetButtonName(null, buttonSave, buttonClear);
        }
        private void panelGrid_Paint(object sender, PaintEventArgs e)
        {
        }

        private void textBoxName_TextChanged(object sender, EventArgs e)
        {
        }
        private void panelContent_Paint(object sender, PaintEventArgs e)
        {
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            if (dataGridView.DataSource is not DataTable dataTable)
                return;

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
    }
}
