using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace EsemkaMart
{
    public partial class ManagePromo : Form
    {
        string mode = "";
        void LoadData()
        {
            Connection.conn.Open();

            SqlDataAdapter da =
                new SqlDataAdapter(
                    @"SELECT
                PromoID,
                ProductID,
                BuyQty,
                Type,
                Reward,
                StartDate,
                EndDate
              FROM Promo",
                    Connection.conn
                );

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvPromo.DataSource = dt;

            Connection.conn.Close();
        }

        private void dgvPromo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            tbProductID.Text =
                dgvPromo.Rows[e.RowIndex]
                .Cells[1].Value.ToString();

            tbBuy.Text =
                dgvPromo.Rows[e.RowIndex]
                .Cells[2].Value.ToString();

            cbPromo.Text =
                dgvPromo.Rows[e.RowIndex]
                .Cells[3].Value.ToString();

            tbReward.Text =
                dgvPromo.Rows[e.RowIndex]
                .Cells[4].Value.ToString();

            dtStart.Value =
                Convert.ToDateTime(
                    dgvPromo.Rows[e.RowIndex]
                    .Cells[5].Value
                );

            dtEnd.Value =
                Convert.ToDateTime(
                    dgvPromo.Rows[e.RowIndex]
                    .Cells[6].Value
                );
        }

        void SetDefault()
        {
            tbProductID.Enabled = false;
            tbName.Enabled = false;

            tbBuy.Enabled = false;
            tbReward.Enabled = false;

            cbPromo.Enabled = false;

            dtStart.Enabled = false;
            dtEnd.Enabled = false;

            btnInsert.Enabled = true;
            btnUpdate.Enabled = true;

            btnSave.Enabled = false;
            btnCancel.Enabled = false;
        }

        void EnableForm()
        {
            tbProductID.Enabled = true;

            tbBuy.Enabled = true;
            tbReward.Enabled = true;

            cbPromo.Enabled = true;

            dtStart.Enabled = true;
            dtEnd.Enabled = true;


            btnInsert.Enabled = false;
            btnUpdate.Enabled = false;

            btnSave.Enabled = true;
            btnCancel.Enabled = true;

          
        }

       

            void GeneratePromoID()
            {
                Connection.conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT ISNULL(MAX(PromoID),0)+1 FROM Promo",
                    Connection.conn
                );

                Connection.conn.Close();
            }
        

        public ManagePromo()
        {
            InitializeComponent();
        }

        private void Manage_Promo_Load(object sender, EventArgs e)
        {
            LoadData();
            SetDefault();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            mode = "insert";
            EnableForm();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            mode = "update";
            EnableForm();
        }

        bool Validation()
        {
            if (
                tbProductID.Text == "" ||
                tbBuy.Text == "" ||
                tbReward.Text == "" ||
                cbPromo.Text == ""
            )
            {
                MessageBox.Show(
                    "All data must be filled"
                );

                return false;
            }

            if (
                !tbBuy.Text.All(char.IsDigit) ||
                !tbReward.Text.All(char.IsDigit)
            )
            {
                MessageBox.Show(
                    "Buy Qty and Reward must numeric"
                );

                return false;
            }

            if (dtEnd.Value < DateTime.Now.Date)
            {
                MessageBox.Show(
                    "End date cannot older than today"
                );

                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Validation())
            {
                return;
            }

            Connection.conn.Open();

            if (mode == "insert")
            {
                SqlCommand cmd =
                    new SqlCommand(
                        @"INSERT INTO Promo
                VALUES(
                    @product,
                    @buyqty,
                    @type,
                    @reward,
                    @start,
                    @end
                )",
                        Connection.conn
                    );

                cmd.Parameters.AddWithValue(
                    "@product",
                    tbProductID.Text
                );

                cmd.Parameters.AddWithValue(
                    "@buyqty",
                    tbBuy.Text
                );

                cmd.Parameters.AddWithValue(
                    "@type",
                    cbPromo.Text
                );

                cmd.Parameters.AddWithValue(
                    "@reward",
                    tbReward.Text
                );

                cmd.Parameters.AddWithValue(
                    "@start",
                    dtStart.Value
                );

                cmd.Parameters.AddWithValue(
                    "@end",
                    dtEnd.Value
                );

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Insert Success"
                );
            }
            else
            {
                SqlCommand cmd =
                    new SqlCommand(
                        @"UPDATE Promo
                SET
                    ProductID=@product,
                    BuyQty=@buyqty,
                    Type=@type,
                    Reward=@reward,
                    StartDate=@start,
                    EndDate=@end
                WHERE PromoID=@id",
                        Connection.conn
                    );

                cmd.Parameters.AddWithValue(
                    "@id",
                    dgvPromo.CurrentRow.Cells[0].Value
                );

                cmd.Parameters.AddWithValue(
                    "@product",
                    tbProductID.Text
                );

                cmd.Parameters.AddWithValue(
                    "@buyqty",
                    tbBuy.Text
                );

                cmd.Parameters.AddWithValue(
                    "@type",
                    cbPromo.Text
                );

                cmd.Parameters.AddWithValue(
                    "@reward",
                    tbReward.Text
                );

                cmd.Parameters.AddWithValue(
                    "@start",
                    dtStart.Value
                );

                cmd.Parameters.AddWithValue(
                    "@end",
                    dtEnd.Value
                );

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Update Success"
                );
            }

            Connection.conn.Close();

            LoadData();

            SetDefault();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            SetDefault();
        }

        private void btnTitik_Click(object sender, EventArgs e)
        {
            ProductForm frm = new ProductForm();
            frm.Show();
            this.Hide();
        }
    }
}

