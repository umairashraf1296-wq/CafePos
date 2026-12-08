using Microsoft.Data.SqlClient;
using System.Data;
using CafePos.Models;

namespace CafePosApp.AppForm
{
    public partial class Items : UserControl
    {
        public string id { get; set; }
        List<Ingredient> lst_Ingredient = new List<Ingredient>();

        public Items()
        {
            InitializeComponent();
        }
        private void Items_Load(object sender, EventArgs e)
        {
            Common.ConfigureGrid(dataGridView);
            Common.ConfigureGrid(dataGridView2);
            Reset();
        }

        private async void Reset()
        {
            try
            {
                DataTable dataTable = await Common.GetDataTable("SpItem");
                dataGridView.DataSource = dataTable;
                if (dataGridView.Columns.Contains("Id"))
                    dataGridView.Columns["Id"].Visible = false;
                Common.fillComboBox("Categories", comboBox1);
                Common.fillComboBox("Ingredients", comboBox2);
                Common.fillComboBox("Units", comboBox3);
                id = "";
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                lst_Ingredient.Clear();
                dataGridView2.Rows.Clear();
                textBoxSearch.Text = "";
                button2.Enabled = true;
                button3.Enabled = false;
                UpdateItemCount(dataTable.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void UpdateItemCount(int Count)
        {
            labelCount.Text = Count == 1 ? "1 Record" : $"{Count} Records";
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dGV_CellContentClick();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
                return;

            if (MessageBox.Show("Delete this item?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                id = Convert.ToString(dataGridView.CurrentRow.Cells[0].Value) ?? "";
                if (string.IsNullOrWhiteSpace(id))
                    return;

                var itemId = StoredProcedure.CreateParameter("@id", id, "int");
                StoredProcedure.GetExecuteNonQuery("Sp_ItemIngredients_Delete", itemId);
                StoredProcedure.GetExecuteNonQuery("SpProductDelete", itemId);
                Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedValue != null && comboBox3.SelectedValue != null &&
                decimal.TryParse(textBox3.Text, out decimal quantity) && quantity > 0)
            {
                var is_Exist = lst_Ingredient.Exists(x => x.Name == comboBox2.Text);
                if (is_Exist == false)
                {
                    Ingredient Ingredientitem = new Ingredient(comboBox2.Text, comboBox3.Text, quantity,
                  Convert.ToInt32(comboBox2.SelectedValue.ToString()), Convert.ToInt32(comboBox3.SelectedValue.ToString()));

                    int n = dataGridView2.Rows.Add();
                    dataGridView2.Rows[n].Cells[0].Value = Ingredientitem.Name;
                    dataGridView2.Rows[n].Cells[2].Value = Ingredientitem.Unit;
                    dataGridView2.Rows[n].Cells[1].Value = Ingredientitem.Quantity;
                    textBox3.Text = "";
                    lst_Ingredient.Add(Ingredientitem);
                }
                else
                {
                    MessageBox.Show("Ingredient is already added", "Info", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("Please select an ingredient, unit and enter a valid quantity.",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //dGV_CellContentClick();
        }
        private void dGV_CellContentClick()
        {
            try
            {
                if (dataGridView.CurrentRow == null)
                    return;

                dataGridView2.Rows.Clear();
                dataGridView2.Refresh();
                dataGridView.CurrentRow.Selected = true;
                id = dataGridView.CurrentRow.Cells[0].Value.ToString();

                textBox1.Text = dataGridView.CurrentRow.Cells[1].Value.ToString();
                textBox2.Text = dataGridView.CurrentRow.Cells[2].Value.ToString();
                comboBox1.Text = dataGridView.CurrentRow.Cells[3].Value.ToString();

                // Get Item Ingredient

                SqlDataAdapter sda = new SqlDataAdapter("Select IngredientId,UntiId,Quantity,Ingredients.Name as [Ingredient Name],Units.Name as [Unit Name] from ItemIngredients Inner Join Ingredients on Ingredients.Id = ItemIngredients.IngredientId Inner Join Units on Units.Id = ItemIngredients.UntiId Where ItemIngredients.ItemId = " + id + "", GlobalConnectionString.Connection());
                DataTable dt = new DataTable();
                sda.Fill(dt);

                lst_Ingredient.Clear();
                dataGridView2.Rows.Clear();

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    int IngredientId = Convert.ToInt32(dt.Rows[i][0]);
                    int UntiId = Convert.ToInt32(dt.Rows[i][1]);
                    int Quantity = Convert.ToInt32(dt.Rows[i][2]);
                    string IngredientName = Convert.ToString(dt.Rows[i][3]);
                    string UnitName = Convert.ToString(dt.Rows[i][4]);

                    Ingredient Ingredientitem = new Ingredient(IngredientName, UnitName, Convert.ToDecimal(Quantity),
                     Convert.ToInt32(IngredientId), Convert.ToInt32(UntiId));

                    int n = dataGridView2.Rows.Add();
                    dataGridView2.Rows[n].Cells[0].Value = Ingredientitem.Name;
                    dataGridView2.Rows[n].Cells[2].Value = Ingredientitem.Unit;
                    dataGridView2.Rows[n].Cells[1].Value = Ingredientitem.Quantity;

                    Common.fillComboBox("Ingredients", comboBox2);
                    Common.fillComboBox("Units", comboBox3);
                    textBox3.Text = "";
                    lst_Ingredient.Add(Ingredientitem);
                }
                button2.Enabled = false;
                button3.Enabled = true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView2.Columns[e.ColumnIndex].Name == "Delete")
            {
                try
                {
                    lst_Ingredient.RemoveAt(e.RowIndex);
                    dataGridView2.Rows.RemoveAt(e.RowIndex);
                }
                catch (Exception)
                {

                }
            }
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            if (dataGridView.DataSource is not DataTable dataTable)
                return;

            string searchText = textBoxSearch.Text.Trim().Replace("'", "''");
            dataTable.DefaultView.RowFilter = string.IsNullOrEmpty(searchText)
                ? string.Empty
                : string.Join(" OR ", dataTable.Columns.Cast<DataColumn>()
                    .Select(column => $"CONVERT([{column.ColumnName}], 'System.String') LIKE '%{searchText}%'"));

            UpdateItemCount(dataTable.DefaultView.Count);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!ValidateItem())
                return;

            try
            {
                var name = StoredProcedure.CreateParameter("@Name", textBox1.Text.Trim(), "string");
                var price = StoredProcedure.CreateParameter("@Prise", textBox2.Text.Trim(), "int");
                var category = StoredProcedure.CreateParameter("@category", comboBox1.SelectedValue.ToString(), "int");
                StoredProcedure.GetExecuteNonQuery("SpProductAdd", name, price, category);

                id = GetLastItemId(textBox1.Text.Trim(), Convert.ToInt32(textBox2.Text.Trim()),
                    Convert.ToInt32(comboBox1.SelectedValue));
                SaveItemIngredients();
                Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!ValidateItem())
                return;

            if (string.IsNullOrWhiteSpace(id))
            {
                MessageBox.Show("Select an item to update.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var itemId = StoredProcedure.CreateParameter("@id", id, "int");
                var name = StoredProcedure.CreateParameter("@Name", textBox1.Text.Trim(), "string");
                var price = StoredProcedure.CreateParameter("@Prise", textBox2.Text.Trim(), "int");
                var category = StoredProcedure.CreateParameter("@category", comboBox1.SelectedValue.ToString(), "int");
                StoredProcedure.GetExecuteNonQuery("SpProductUpdate", itemId, name, price, category);

                var deleteId = StoredProcedure.CreateParameter("@id", id, "int");
                StoredProcedure.GetExecuteNonQuery("Sp_ItemIngredients_Delete", deleteId);
                SaveItemIngredients();
                Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private bool ValidateItem()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Enter item name.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return false;
            }
            if (!int.TryParse(textBox2.Text, out int price) || price < 0)
            {
                MessageBox.Show("Enter a valid item price.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return false;
            }
            if (comboBox1.SelectedValue == null || Convert.ToInt32(comboBox1.SelectedValue) <= 0)
            {
                MessageBox.Show("Select an item category.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (lst_Ingredient.Count == 0)
            {
                MessageBox.Show("Add at least one ingredient.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private string GetLastItemId(string name, int price, int categoryId)
        {
            using SqlConnection connection = GlobalConnectionString.Connection();
            using SqlCommand command = new(
                "SELECT TOP 1 Id FROM Items WHERE ItemName = @Name AND ItemPrice = @Price AND CategoryId = @CategoryId ORDER BY Id DESC",
                connection);
            command.Parameters.AddWithValue("@Name", name);
            command.Parameters.AddWithValue("@Price", price);
            command.Parameters.AddWithValue("@CategoryId", categoryId);
            connection.Open();
            return Convert.ToString(command.ExecuteScalar()) ?? "";
        }

        private void SaveItemIngredients()
        {
            foreach (Ingredient ingredient in lst_Ingredient)
            {
                var itemId = StoredProcedure.CreateParameter("@ItemId", id, "int");
                var ingredientId = StoredProcedure.CreateParameter("@IngredientId", ingredient.IngredientId.ToString(), "int");
                var unitId = StoredProcedure.CreateParameter("@UnitId", ingredient.UnitId.ToString(), "int");
                var quantity = StoredProcedure.CreateParameter("@Quantity", ingredient.Quantity.ToString(System.Globalization.CultureInfo.InvariantCulture), "decimal");
                StoredProcedure.GetExecuteNonQuery("Sp_ItemIngredients_Add", itemId, ingredientId, unitId, quantity);
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            Reset();
        }
    }
    public class Ingredient
    {
        public string Name { get; set; }
        public int IngredientId { get; set; }
        public string Unit { get; set; }
        public int UnitId { get; set; }
        public decimal Quantity { get; set; }
        public Ingredient(string Name, string Unit, decimal Quantity, int IngredientId, int UnitId)
        {
            this.Name = Name;
            this.Unit = Unit;
            this.Quantity = Quantity;
            this.IngredientId = IngredientId;
            this.UnitId = UnitId;
        }
    }
}