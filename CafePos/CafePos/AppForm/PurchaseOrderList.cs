using CafePos.Models;
using System.Data;

namespace CafePos.AppForm
{
    public partial class PurchaseOrderList : UserControl
    {
        public PurchaseOrderList()
        {
            InitializeComponent();
        }

        private void PurchaseOrderList_Load(object sender, EventArgs e)
        {
            labellist.Text = "Purchase Order List";

            Reset();
            Common.ConfigureGrid(dataGridView);
            Common.dateTimePicker(dateTimePicker1);
            Common.dateTimePicker(dateTimePicker2);
            buttonSave.Text = "Search";
        }
        private async void Reset()
        {
            try
            {
                DataTable dt =await Common.GetDataTable("SpPurchaseOrderList");
                dataGridView.DataSource = dt;
            
                if (dataGridView.Columns.Contains("Id"))
                    dataGridView.Columns["Id"].Visible = false;
                
                ApplySearch();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void buttonSave_Click_1(object sender, EventArgs e)
        {
            try
            {
                var toDate = dateTimePicker2.Value.AddDays(+1).ToString("yyyy-MM-dd");
                var From = StoredProcedure.CreateParameter("@From", dateTimePicker1.Text, "datetime");
                var To = StoredProcedure.CreateParameter("@To", toDate, "datetime");
                var Action = StoredProcedure.CreateParameter("@Action", "FromTo", "string");
                DataTable dt = await StoredProcedure.GetDataTable("SpPurchaseOrderList", From, To, Action);
                dataGridView.DataSource = dt;
                ApplySearch();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearch();
        }

        private void ApplySearch()
        {
            if (dataGridView.DataSource is not DataTable dataTable)
            {
                UpdateSummary(0, 0);
                return;
            }

            string searchText = textBoxSearch.Text.Trim()
                .Replace("'", "''")
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("*", "[*]");

            dataTable.DefaultView.RowFilter = string.IsNullOrEmpty(searchText)
                ? string.Empty
                : string.Join(" OR ", dataTable.Columns.Cast<DataColumn>()
                    .Select(column =>
                        $"CONVERT([{column.ColumnName}], 'System.String') LIKE '%{searchText}%'"));

            decimal total = 0;
            foreach (DataRowView row in dataTable.DefaultView)
            {
                if (dataTable.Columns.Contains("Total Amount") &&
                    row["Total Amount"] != DBNull.Value)
                {
                    total += Convert.ToDecimal(row["Total Amount"]);
                }
            }

            UpdateSummary(dataTable.DefaultView.Count, total);
        }

        private void UpdateSummary(int count, decimal total)
        {
            labelCount.Text = count == 1
                ? "1 PURCHASE ORDER"
                : $"{count} PURCHASE ORDERS";
            label4.Text = total.ToString("N0");
        }

        #region No Need 

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelGrid_Paint(object sender, PaintEventArgs e)
        {

        }
        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }
        #endregion
    }
}
