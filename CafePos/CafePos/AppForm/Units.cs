using System.Data;
using CafePos.Models;

namespace CafePos.AppForm
{
    public partial class Units : UserControl
    {
        public int Getid { get; set; }
        public Units()
        {
            InitializeComponent();
        }

        private void Units_Load(object sender, EventArgs e)
        {

            Common.ConfigureGrid(dataGridViewUnits);
            Reset();
            buttonClear.Location = new Point(1130, 42);
        }
        private async void Reset()
        {
            Getid = 0;
            textBoxSearch.Text = "";
            textBoxName.Text = "";
            Common.SetButtonName(buttonSave, null, buttonClear);
            buttonSave.Show();

            DataTable dataTable = await Common.GetDataTable("SpUnits");
            dataGridViewUnits.ClearSelection();
            dataGridViewUnits.Refresh();
            dataGridViewUnits.DataSource = dataTable;

            if (dataGridViewUnits.Columns.Contains("Id"))
                dataGridViewUnits.Columns["Id"].Visible = false;

            UpdateCount(dataTable.Rows.Count);
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (textBoxName.Text != string.Empty)
            {
                if (Getid > 0)
                    GetExecuteNonQuery("Update");
                else
                    GetExecuteNonQuery("Save");
            }
            else
                MessageBox.Show("Enter Item Name", "Warning", MessageBoxButtons.OK);
        }


        private void buttonClear_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            if (dataGridViewUnits.DataSource is not DataTable dataTable)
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

        private void UpdateCount(int count)
        {
            labelCount.Text = count == 1 ? "1 UNIT" : $"{count} UNITS";
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewUnits.CurrentRow == null)
                    return;

                dataGridViewUnits.CurrentRow.Selected = true;
                dataGridViewUnits.CurrentRow.Selected = true;
                Getid = Convert.ToInt32(dataGridViewUnits.CurrentRow.Cells[0].Value.ToString());
                textBoxName.Text = dataGridViewUnits.CurrentRow.Cells[2].Value.ToString();
                Common.SetButtonName(null, buttonSave, buttonClear);


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Delete this unit?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                Getid = Convert.ToInt16(dataGridViewUnits.CurrentRow.Cells[0].Value.ToString());
                if (Getid > 0)
                {
                    Common.DeleteRow("SpUnits", Getid);
                    Reset();
                }
            }
        }

        private void GetExecuteNonQuery(string _Action)
        {
            try
            {
                var id = StoredProcedure.CreateParameter("@id", Getid.ToString(), "int");
                var Name = StoredProcedure.CreateParameter("@Name", textBoxName.Text, "string");
                var Action = StoredProcedure.CreateParameter("@Action", _Action, "string");
                if (_Action == "Save")
                    StoredProcedure.GetExecuteNonQuery("SpUnits", Action, Name);
                else if (_Action == "Update")
                    StoredProcedure.GetExecuteNonQuery("SpUnits", Action, id, Name);
                Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #region
        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }
        private void panelContent_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void panelForm_Paint(object sender, PaintEventArgs e)
        {

        }
        private void panelContent_Paint(object sender, PaintEventArgs e)
        {
        }
        private void dataGridViewUnits_SelectionChanged(object sender, EventArgs e)
        {
        }
        private void dataGridViewUnits_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void panelGrid_Paint(object sender, PaintEventArgs e)
        {

        }
        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }
        #endregion
    }
}
