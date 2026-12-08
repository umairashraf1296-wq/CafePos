using System.Data;
using CafePos.Models;

namespace CafePos.AppForm
{
    public partial class SupplierLedgerControl : UserControl
    {
        public SupplierLedgerControl()
        {
            InitializeComponent();
        }
        private void SupplierLedgerControl_Load(object sender, EventArgs e)
        {
            Reset();
            Common.ConfigureGrid(dataGridView);
            buttonClear.Hide();
            buttonSave.Hide();
            textBoxSearch.Hide();
            labelList.Text = "Supplier Ledger List";

        }

        private async void Reset()
        {
            DataTable dataTable = await Common.GetDataTable("SpSupplierLedger");
            dataGridView.ClearSelection();
            dataGridView.Refresh();
            dataGridView.DataSource = dataTable;

            Common.fillComboBox("Vendor", comboBox1);
            Common.SetButtonName(null, null, button1);
            //UpdateCount(dataTable.Rows.Count);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Reset();
        }
    }
}
