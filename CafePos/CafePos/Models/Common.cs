using System.Data;
using System.Windows.Forms;

namespace CafePos.Models
{
    public static class Common
    {
        public static void ConfigureGrid(DataGridView dataGridView)
        {
            dataGridView.EnableHeadersVisualStyles = false;
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 41, 55);
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView.ColumnHeadersHeight = 42;
            dataGridView.RowTemplate.Height = 38;
            dataGridView.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dataGridView.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridView.DefaultCellStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
            dataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            dataGridView.GridColor = Color.FromArgb(229, 231, 235);
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.BorderStyle = BorderStyle.None;
            dataGridView.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        }
        public static void dateTimePicker(DateTimePicker dateTimePicker)
        {
            dateTimePicker.CustomFormat = "yyyy-MM-dd";
            dateTimePicker.Format = DateTimePickerFormat.Custom;
        }

        public static void SetButtonName(Button? Save, Button? Update, Button? Reset)
        {
            if (Save != null)
                Save.Text = "Save";
            if (Update != null)
                Update.Text = "Update";
            if (Reset != null)
                Reset.Text = "Reset";
        }
        public static void setlabel(Label labelName)
        {
            labelName.AutoSize = true;
            labelName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelName.ForeColor = Color.FromArgb(55, 65, 81);
            labelName.Size = new Size(116, 23);
        }
        public async static Task<DataTable> GetDataTable(string StoredProcedureName)
        {
            DataTable dataTable = new DataTable();
            try
            {
                var Action = StoredProcedure.CreateParameter("@Action", "List", "string");
                dataTable = await StoredProcedure.GetDataTable(StoredProcedureName, Action);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return dataTable;
        }
        public static async void fillComboBox(string Type, ComboBox ComboBox)
        {
            try
            {
                var Action = StoredProcedure.CreateParameter("@Action", Type, "string");
                DataTable dataTable = await StoredProcedure.GetDataTable("SpFillComboBox", Action);
                DataRow row = dataTable.NewRow();
                if (dataTable != null)
                {
                    row[0] = 0;
                    row[1] = "--Select--";
                    dataTable.Rows.InsertAt(row, 0);
                    ComboBox.DataSource = dataTable;
                    ComboBox.DisplayMember = "Name";
                    ComboBox.ValueMember = "Id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public static void setfillComboBox(ComboBox ComboBox) =>
                  ComboBox.Font = new Font("Microsoft Sans Serif", 11.25F);

        public static void DeleteRow(string StoredProcedureName, int Id)
        {
            try
            {
                if (MessageBox.Show("Are you sure to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    var id = StoredProcedure.CreateParameter("@id", Id.ToString(), "int");
                    var Action = StoredProcedure.CreateParameter("@Action", "Delete", "string");
                    StoredProcedure.GetExecuteNonQuery(StoredProcedureName, Action, id);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
