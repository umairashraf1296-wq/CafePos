using System.Data;
using CafePos.Models;

namespace CafePos.AppForm
{
    public partial class SalesReport : UserControl
    {
        public SalesReport()
        {
            InitializeComponent();
        }

        private void SalesReport_Load(object sender, EventArgs e)
        {
            Common.ConfigureGrid(dataGridView);
            labellist.Text = "MONTHLY SALES REPORT";
            Reset();
        }

        private async void Reset()
        {
            try
            {
                string query = "Select FORMAT(CreatedOn, 'MMMM-yyyy') As DATE,floor(Sum(NetAmount)) As [TOTAL AMOUNT] from [SalesOrder] Group by FORMAT(CreatedOn, 'MMMM-yyyy') ";
                DataTable dataTable = await StoredProcedure.GetDataTable(query);
                dataGridView.DataSource = dataTable;
                ApplySearch();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void textSearchBox_TextChanged(object sender, EventArgs e)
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

            string searchText = textSearchBox.Text.Trim()
                .Replace("'", "''")
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("*", "[*]");

            dataTable.DefaultView.RowFilter = string.IsNullOrEmpty(searchText)
                ? string.Empty
                : $"CONVERT([DATE], 'System.String') LIKE '%{searchText}%'";

            decimal total = 0;
            foreach (DataRowView row in dataTable.DefaultView)
            {
                if (dataTable.Columns.Contains("TOTAL AMOUNT") &&
                    row["TOTAL AMOUNT"] != DBNull.Value)
                {
                    total += Convert.ToDecimal(row["TOTAL AMOUNT"]);
                }
            }

            UpdateSummary(dataTable.DefaultView.Count, total);
        }

        private void UpdateSummary(int Count, decimal total)
        {
            //   labelCount.Text = count == 1 ? "1 MONTH" : $"{count} MONTHS";
            labelCount.Text = Count == 1 ? "1 Record" : $"{Count} Records";
            label4.Text = total.ToString("N0");
        }
    }
}
