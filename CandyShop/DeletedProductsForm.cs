using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CandyShop
{
    public partial class DeletedProductsForm : Form
    {
        private int selectedProductId = -1;

        public DeletedProductsForm()
        {
            InitializeComponent();
        }

        private void DeletedProductsForm_Load(object sender, EventArgs e)
        {
            this.Text = "Удалённые товары";
            this.StartPosition = FormStartPosition.CenterScreen;

            dgvDeletedProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDeletedProducts.MultiSelect = false;
            dgvDeletedProducts.ReadOnly = true;
            dgvDeletedProducts.AllowUserToAddRows = false;
            dgvDeletedProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDeletedProducts.RowHeadersVisible = false;

            dgvDeletedProducts.BackgroundColor = System.Drawing.Color.White;
            dgvDeletedProducts.BorderStyle = BorderStyle.None;
            dgvDeletedProducts.GridColor = System.Drawing.Color.FromArgb(230, 230, 230);

            dgvDeletedProducts.EnableHeadersVisualStyles = false;
            dgvDeletedProducts.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            dgvDeletedProducts.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvDeletedProducts.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dgvDeletedProducts.ColumnHeadersHeight = 35;

            dgvDeletedProducts.DefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            dgvDeletedProducts.DefaultCellStyle.SelectionBackColor =
                System.Drawing.Color.FromArgb(41, 128, 185);
            dgvDeletedProducts.DefaultCellStyle.SelectionForeColor =
                System.Drawing.Color.White;
            dgvDeletedProducts.RowTemplate.Height = 30;

            StyleButton(btnRestore, System.Drawing.Color.FromArgb(52, 152, 219), System.Drawing.Color.White);

            LoadDeletedProducts();
        }

        private void StyleButton(Button button, System.Drawing.Color backColor, System.Drawing.Color foreColor)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        private void LoadDeletedProducts()
        {
            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            Id,
                            Name AS [Название],
                            Price AS [Цена],
                            Unit AS [Ед. изм.],
                            DeletedAt AS [Дата удаления]
                        FROM Products
                        WHERE IsDeleted = 1
                        ORDER BY DeletedAt DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    dgvDeletedProducts.DataSource = table;

                    dgvDeletedProducts.Columns["Id"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки удалённых товаров: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvDeletedProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedProductId = Convert.ToInt32(
                dgvDeletedProducts.Rows[e.RowIndex].Cells["Id"].Value
            );
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (selectedProductId < 0)
            {
                MessageBox.Show(
                    "Выберите товар.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        UPDATE Products
                        SET IsDeleted = 0,
                            DeletedAt = NULL
                        WHERE Id = @Id";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", selectedProductId);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Товар восстановлен.",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                selectedProductId = -1;

                LoadDeletedProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка восстановления: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}