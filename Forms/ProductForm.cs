using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace EsemkaMart
{
    public partial class ProductForm : Form
    {
        SqlDataAdapter da;
        DataTable dt;

        public string ProductID;
        public string ProductName;
        public int ProductPrice;

        void LoadProduct(string search = "")
        {
            string query = @"SELECT 
                        ProdukId,
                        Name,
                        Specification,
                        SellPrice
                     FROM Produk
                     WHERE ProdukId LIKE @search
                     OR Name LIKE @search";

            da = new SqlDataAdapter(query, Connection.conn);

            da.SelectCommand.Parameters.AddWithValue(
                "@search",
                "%" + search + "%"
            );

            dt = new DataTable();

            da.Fill(dt);

            dgvProduct.DataSource = dt;

            dgvProduct.Columns[0].HeaderText = "ProductID";
            dgvProduct.Columns[1].HeaderText = "Name";
            dgvProduct.Columns[2].HeaderText = "Specification";
            dgvProduct.Columns[3].HeaderText = "Price";

            dgvProduct.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvProduct.AllowUserToAddRows = false;
            dgvProduct.ReadOnly = true;
        }

        public ProductForm()
        {
            InitializeComponent();
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            LoadProduct();

            dgvProduct.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvProduct.MultiSelect = false;
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProduct(tbSearch.Text);
        }

        private void btnChoose_Click(object sender, EventArgs e)
        {
            if (dgvProduct.CurrentRow == null)
            {
                MessageBox.Show("Choose product first");
                return;
            }

            ProductID =
                dgvProduct.CurrentRow.Cells[0].Value.ToString();

            ProductName =
                dgvProduct.CurrentRow.Cells[1].Value.ToString();

            ProductPrice =
                Convert.ToInt32(
                    dgvProduct.CurrentRow.Cells[3].Value
                );

            this.DialogResult = DialogResult.OK;

            this.Close();
        }

        private void dgvProduct_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            btnChoose.PerformClick();
        }
    }
    
}
