using CafePos.Models;
using System.Data;
namespace CafePos.AppForm
{
    public partial class Expenses : UserControl
    {
        public Expenses()
        {
            InitializeComponent();
        }

        private void Expenses_Load(object sender, EventArgs e)
        {
            Common.ConfigureGrid(dataGridView);
            Common.SetButtonName(buttonSave, buttonUpdate, buttonClear);
            Common.dateTimePicker(dateTimePicker1);
            Common.setlabel(label1);
            Common.setlabel(label2);
            Common.setlabel(label3);
            Common.setlabel(label4);
            labelList.Text = "EXPENSES LIST";
            Reset();
            comboBox1.Font = new Font("Microsoft Sans Serif", 11.25F);
            comboBox2.Font = new Font("Microsoft Sans Serif", 11.25F);

        }

        private async void Reset()
        {
            try
            {
                DataTable dataTable = await Common.GetDataTable("SpExpenses");
                dataGridView.DataSource = dataTable;
                this.buttonSave.Enabled = true;
                buttonUpdate.Enabled = false;
                Common.fillComboBox("ExpensType", comboBox1);
                Common.fillComboBox("PaymentMode", comboBox2);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void dataGridViewUnits_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            Reset();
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
    }
}
