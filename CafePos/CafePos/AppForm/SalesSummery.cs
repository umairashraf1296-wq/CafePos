using System.Data;
using CafePos.Models;

namespace CafePos.AppForm
{
    public partial class SalesSummery : UserControl
    {
        public SalesSummery()
        {
            InitializeComponent();
        }

        private void SalesSummery_Load(object sender, EventArgs e)
        {
            Common.ConfigureGrid(dataGridView);
            Common.dateTimePicker(dateTimePicker1);
            Common.dateTimePicker(dateTimePicker2);
            Reset();
        }
        private async void Reset()
        {
            try
            {
                DataTable dt = await Common.GetDataTable("SpSalesSummery");
                dataGridView.DataSource = dt;
                decimal totalAmount = 0;

                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    if (!row.IsNewRow && row.Cells[2].Value != DBNull.Value)
                        totalAmount += Convert.ToDecimal(row.Cells[2].Value);
                }

                textBox4.Text = totalAmount.ToString();

                // Get Total Discount
                DataTable dataTable1 = await StoredProcedure.GetDataTable("Select FLOOR(Sum(DiscountAmount))  As DA from SalesOrder");

                decimal totalDiscount = 0;

                if (dataTable1.Rows.Count > 0 && dataTable1.Rows[0][0] != DBNull.Value)
                    totalDiscount = Convert.ToDecimal(dataTable1.Rows[0][0]);

                textBox5.Text = totalDiscount.ToString();

                decimal netAmount = totalAmount - totalDiscount;

                textBox3.Text = netAmount.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
