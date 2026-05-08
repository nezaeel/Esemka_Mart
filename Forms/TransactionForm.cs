using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace EsemkaMart
{
    public partial class TransactionForm : Form
    {
        DataTable dt = new DataTable();

        int grandTotal = 0;

        public TransactionForm()
        {
            InitializeComponent();
        }

        private void TransactionForm_Load(object sender, EventArgs e)
        {
            label3.Text = DateTime.Now.ToString("dd/MM/yyyy");

            GenerateTransactionID();

            CreateTable();

            lblPromo.Text = "-";

            lblTotal.Text = "Rp. 0";

            dgvTransaction.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvTransaction.MultiSelect = false;
        }

        void GenerateTransactionID()
        {
            try
            {
                if (Connection.conn.State == ConnectionState.Open)
                    Connection.conn.Close();

                Connection.conn.Open();

                string query =
                    "SELECT TOP 1 TrxId FROM HeaderTrx ORDER BY TrxId DESC";

                SqlCommand cmd =
                    new SqlCommand(query, Connection.conn);

                object result = cmd.ExecuteScalar();

                string newID = "";

                if (result == null)
                {
                    newID =
                        DateTime.Now.ToString("yyyyMM") + "00001";
                }
                else
                {
                    string lastID = result.ToString();

                    int number =
                        int.Parse(lastID.Substring(6, 5)) + 1;

                    newID =
                        DateTime.Now.ToString("yyyyMM") +
                        number.ToString("D5");
                }

                lblTransactionID.Text = newID;

                Connection.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        void CreateTable()
        {
            dt.Columns.Add("ProductID");
            dt.Columns.Add("Name");
            dt.Columns.Add("Qty");
            dt.Columns.Add("Price");
            dt.Columns.Add("Subtotal");

            dgvTransaction.DataSource = dt;

            dgvTransaction.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvTransaction.AllowUserToAddRows = false;

            dgvTransaction.ReadOnly = true;
        }

      
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            ProductForm frm = new ProductForm();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                tbProductID.Text = frm.ProductID;

                tbName.Text = frm.ProductName;

                tbPrice.Text = frm.ProductPrice.ToString();

                ShowPromo(frm.ProductID);
            }
        }

      
        void ShowPromo(string productID)
        {
            try
            {
                if (Connection.conn.State == ConnectionState.Open)
                    Connection.conn.Close();

                Connection.conn.Open();

                string query =
                    @"SELECT TOP 1 *
                      FROM Promo
                      WHERE ProdukId = @id
                      AND StartDate <= GETDATE()
                      AND EndDate >= GETDATE()";

                SqlCommand cmd =
                    new SqlCommand(query, Connection.conn);

                cmd.Parameters.AddWithValue("@id", productID);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    lblPromo.Text =
                        dr["Type"].ToString() +
                        " " +
                        dr["Reward"].ToString();
                }
                else
                {
                    lblPromo.Text = "No Promo";
                }

                Connection.conn.Close();
            }
            catch
            {
                lblPromo.Text = "No Promo";
            }
        }

      
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (tbProductID.Text == "")
                {
                    MessageBox.Show("Choose product first");
                    return;
                }

                int qty =
                    Convert.ToInt32(nudQty.Value);

                int price =
                    Convert.ToInt32(tbPrice.Text);

                int subtotal = qty * price;

                bool found = false;

                foreach (DataRow row in dt.Rows)
                {
                    if (row["ProductID"].ToString()
                        == tbProductID.Text)
                    {
                        int oldQty =
                            Convert.ToInt32(row["Qty"]);

                        oldQty += qty;

                        row["Qty"] = oldQty;

                        row["Subtotal"] =
                            oldQty *
                            Convert.ToInt32(row["Price"]);

                        found = true;

                        break;
                    }
                }

                if (!found)
                {
                    dt.Rows.Add(
                        tbProductID.Text,
                        tbName.Text,
                        qty,
                        price,
                        subtotal
                    );
                }

                CalculateTotal();

                ClearProduct();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

       
        void CalculateTotal()
        {
            grandTotal = 0;

            foreach (DataRow row in dt.Rows)
            {
                grandTotal +=
                    Convert.ToInt32(row["Subtotal"]);
            }

            lblTotal.Text =
                "Rp. " + grandTotal.ToString("N0");
        }

        void ClearProduct()
        {
            tbProductID.Clear();

            tbName.Clear();

            tbPrice.Clear();

            nudQty.Value = 1;

            lblPromo.Text = "-";
        }

       
        private void btnRemove_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvTransaction.CurrentRow != null)
                {
                    dgvTransaction.Rows.RemoveAt(
                        dgvTransaction.CurrentRow.Index);

                    CalculateTotal();
                }
            }
            catch
            {
                MessageBox.Show("Choose row first");
            }
        }

        
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No Transaction");
                return;
            }

            PaymentForm frm = new PaymentForm();

            frm.transactionID =
                lblTransactionID.Text;

            frm.totalPayment =
                grandTotal;

            frm.transactionTable =
                dt;

            frm.ShowDialog();
        }

        // =========================
        // DOUBLE CLICK REMOVE
        // =========================
        private void dgvTransaction_CellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            btnRemove.PerformClick();
        }
    }
}