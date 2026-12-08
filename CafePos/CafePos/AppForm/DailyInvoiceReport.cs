using System.Data;
using CafePos.Models;
using Microsoft.VisualBasic;

namespace CafePos.AppForm
{
    public partial class DailyInvoiceReport : UserControl
    {
        private const string SpName = "SpDailyInvoiceReport";

        public DailyInvoiceReport()
        {
            InitializeComponent();
        }

        private async void DailyInvoiceReport_Load(object sender, EventArgs e)
        {
            Common.ConfigureGrid(dataGridView);
            Common.dateTimePicker(dateTimePicker1);
            Common.dateTimePicker(dateTimePicker2);
            labellist.Text = "DAILY INVOICE REPORT";
            await LoadReportAsync();
        }

        public async void Reset()
        {
            await LoadReportAsync();
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;
            textBoxSearch.Text = "";
        }

        private async Task LoadReportAsync()
        {
            try
            {
                DataTable dataTable = await Common.GetDataTable(SpName);
                dataGridView.DataSource = dataTable;
                ApplySearch();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                string toDate = dateTimePicker2.Value.AddDays(1).ToString("yyyy-MM-dd");
                var from = StoredProcedure.CreateParameter("@From", dateTimePicker1.Text, "datetime");
                var to = StoredProcedure.CreateParameter("@To", toDate, "datetime");
                var action = StoredProcedure.CreateParameter("@Action", "SerarchByDate", "string");
                DataTable dataTable = await StoredProcedure.GetDataTable(SpName, from, to, action);

                dataGridView.DataSource = dataTable;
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
                UpdateSummary(0, 0, 0, 0);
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

            decimal totalAmount = 0;
            decimal discountAmount = 0;
            decimal netAmount = 0;

            if (dataTable.Columns.Count >= 4)
            {
                foreach (DataRowView row in dataTable.DefaultView)
                {
                    totalAmount += GetAmount(row[1]);
                    discountAmount += GetAmount(row[2]);
                    netAmount += GetAmount(row[3]);
                }
            }

            UpdateSummary(dataTable.DefaultView.Count, totalAmount, discountAmount, netAmount);
        }

        private static decimal GetAmount(object value)
        {
            return value == DBNull.Value ? 0 : Convert.ToDecimal(value);
        }

        private void UpdateSummary(int count, decimal totalAmount, decimal discountAmount, decimal netAmount)
        {
            labelCount.Text = count == 1
                ? "1 INVOICE"
                : $"{count} INVOICES";
            label4.Text = totalAmount.ToString("N0");
            textBox1.Text = discountAmount.ToString("N0");
            textBox2.Text = netAmount.ToString("N0");
        }

        private void resetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Reset();
        }
    }
}
