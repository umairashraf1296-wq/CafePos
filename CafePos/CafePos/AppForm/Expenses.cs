using System.Data;
using CafePos.Models;
namespace CafePos.AppForm
{
    public partial class Expenses : UserControl
    {
        private int Id { get; set; }
        private string SpName { get; set; }
        public Expenses()
        {
            InitializeComponent();
        }

        private void Expenses_Load(object sender, EventArgs e)
        {
            Common.ConfigureGrid(dataGridView);
            Common.dateTimePicker(dateTimePicker1);
            Label[] labels = { label1, label2, label3, label4, label5 };
            foreach (Label label in labels)
                Common.setlabel(label);
            Common.setfillComboBox(comboBox1);
            Common.setfillComboBox(comboBox2);
            SpName = "SpExpenses";
            labelList.Text = "EXPENSES LIST";
            Common.dateTimePicker(dateTimePicker1);
            Reset();

        }

        private async void Reset()
        {
            try
            {
                DataTable dataTable = await Common.GetDataTable(SpName);
                dataGridView.DataSource = dataTable;

                if (dataGridView.Columns.Contains("Id"))
                    dataGridView.Columns["Id"].Visible = false;

                Common.fillComboBox("ExpensType", comboBox1);
                Common.fillComboBox("PaymentMode", comboBox2);
                Common.SetButtonName(buttonSave, null, buttonClear);
                textBox1.Text = "";
                textBox2.Text = "";
                textBoxSearch.Text = "";
                dateTimePicker1.Value = DateTime.Now;
                UpdateCount(dataTable.DefaultView.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void buttonClear_Click(object sender, EventArgs e) => Reset();
        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != string.Empty && comboBox1.Text != "--Select--" && comboBox2.Text != "--Select--" && textBox2.Text != string.Empty)
            {
                if (Id > 0)
                    GetExecuteNonQuery("Update");
                else
                    GetExecuteNonQuery("Save");
                Reset();
            }
            else
            {
                MessageBox.Show("Please fill all the fields.");
            }
        }
        private void GetExecuteNonQuery(string _Action)
        {
            try
            {
                var id = StoredProcedure.CreateParameter("@id", Id.ToString(), "int");

                var Amount = StoredProcedure.CreateParameter("@Amount", textBox1.Text, "decimal");
                var Description = StoredProcedure.CreateParameter("@Description", textBox2.Text, "string");
                var ExpenseId = StoredProcedure.CreateParameter("@ExpenseId", comboBox1.SelectedValue.ToString(), "int");
                var PaymentId = StoredProcedure.CreateParameter("@PaymentId", comboBox2.SelectedValue.ToString(), "int");
                var Date = StoredProcedure.CreateParameter("@Date", dateTimePicker1.Text, "datetime");

                var Action = StoredProcedure.CreateParameter("@Action", _Action, "string");
                if (_Action == "Save")
                {
                    StoredProcedure.GetExecuteNonQuery(SpName, Action, Amount, ExpenseId, PaymentId, Description, Date);
                    MessageBox.Show("Record saved successfully.");
                }
                else
                {
                    StoredProcedure.GetExecuteNonQuery(SpName, Action, Amount, ExpenseId, PaymentId, Description, Date, id);
                    MessageBox.Show("Record updated successfully.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #region No Need
        private void dataGridViewUnits_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panelForm_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelGrid_Paint(object sender, PaintEventArgs e)
        {

        }

        #endregion
        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Id = Convert.ToInt16(dataGridView.CurrentRow.Cells[0].Value.ToString());
            if (Id > 0)
            {
                Common.DeleteRow(SpName, Id);
                Reset();
            }
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
                return;

            dataGridView.CurrentRow.Selected = true;
            Id = Convert.ToInt16(dataGridView.CurrentRow.Cells[0].Value.ToString());
            comboBox1.Text = dataGridView.CurrentRow.Cells[2].Value.ToString();
            textBox1.Text = dataGridView.CurrentRow.Cells[3].Value.ToString();
            comboBox2.Text = dataGridView.CurrentRow.Cells[4].Value.ToString();
            textBox2.Text = dataGridView.CurrentRow.Cells[5].Value.ToString();
            dateTimePicker1.Text = dataGridView.CurrentRow.Cells[6].Value.ToString();
            Common.SetButtonName(null, buttonSave, buttonClear);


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

        private void UpdateCount(int Count)
        {
            labelCount.Text = Count == 1 ? "1 Record" : $"{Count} Records";
        }
    }
}