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
    public partial class PaymentForm : Form
    {
        public string transactionID;

        public int totalPayment;

        public DataTable transactionTable;

        int discount = 0;

        int grandTotal = 0;

        string memberID = "";

        public PaymentForm()
        {
            InitializeComponent();
        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {
            lblSubtotal.Text =
                "Rp. " + totalPayment.ToString("N0");

            lblDiscount.Text = "Rp. 0";

            lblTotal.Text =
                "Rp. " + totalPayment.ToString("N0");

            tbCardNumber.Enabled = false;
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            try
            {
                if (tbMemberID.Text == "")
                {
                    MessageBox.Show("Input Member ID");
                    return;
                }

                if (Connection.conn.State == ConnectionState.Open)
                    Connection.conn.Close();

                Connection.conn.Open();

                string query =
                    @"SELECT *
                      FROM Member
                      WHERE MemberId = @id
                      AND Expired >= GETDATE()";

                SqlCommand cmd =
                    new SqlCommand(query, Connection.conn);

                cmd.Parameters.AddWithValue(
                    "@id",
                    tbMemberID.Text
                );

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    memberID =
                        dr["MemberId"].ToString();

                    discount =
                        totalPayment / 100;

                    grandTotal =
                        totalPayment - discount;

                    lblDiscount.Text =
                        "Rp. " +
                        discount.ToString("N0");

                    lblTotal.Text =
                        "Rp. " +
                        grandTotal.ToString("N0");

                    MessageBox.Show("Member Valid");
                }
                else
                {
                    memberID = "";

                    discount = 0;

                    grandTotal = totalPayment;

                    lblDiscount.Text = "Rp. 0";

                    lblTotal.Text =
                        "Rp. " +
                        totalPayment.ToString("N0");

                    MessageBox.Show(
                        "Member not found or expired"
                    );
                }

                Connection.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void rbCash_CheckedChanged(
            object sender,
            EventArgs e)
        {
            tbCardNumber.Enabled = false;

            tbCardNumber.Clear();
        }

        
        private void rbCard_CheckedChanged(
            object sender,
            EventArgs e)
        {
            tbCardNumber.Enabled = true;
        }

        
        private void btnPay_Click(object sender, EventArgs e)
        {
            try
            {
               
                if (rbCard.Checked)
                {
                    if (tbCardNumber.TextLength != 16)
                    {
                        MessageBox.Show(
                            "Card Number must be 16 digit"
                        );

                        return;
                    }
                }

                if (grandTotal == 0)
                    grandTotal = totalPayment;

                SaveTransaction();

                SaveDetailTransaction();

                MessageBox.Show(
                    "Payment Success"
                );

                StrukForm frm = new StrukForm();

                frm.transactionID = transactionID;

                frm.total = totalPayment;

                frm.discount = discount;

                frm.grandTotal = grandTotal;

                frm.memberID = memberID;

                frm.transactionTable =
                    transactionTable;

                frm.ShowDialog();

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

       
        void SaveTransaction()
        {
            if (Connection.conn.State == ConnectionState.Open)
                Connection.conn.Close();

            Connection.conn.Open();

            string query =
                @"INSERT INTO HeaderTrx
                  VALUES
                  (
                    @id,
                    @date,
                    1,
                    @member
                  )";

            SqlCommand cmd =
                new SqlCommand(query, Connection.conn);

            cmd.Parameters.AddWithValue(
                "@id",
                transactionID
            );

            cmd.Parameters.AddWithValue(
                "@date",
                DateTime.Now
            );

            if (memberID == "")
            {
                cmd.Parameters.AddWithValue(
                    "@member",
                    DBNull.Value
                );
            }
            else
            {
                cmd.Parameters.AddWithValue(
                    "@member",
                    memberID
                );
            }

            cmd.ExecuteNonQuery();

            Connection.conn.Close();
        }

       
        void SaveDetailTransaction()
        {
            if (Connection.conn.State == ConnectionState.Open)
                Connection.conn.Close();

            Connection.conn.Open();

            foreach (DataRow row in transactionTable.Rows)
            {
                string query =
                    @"INSERT INTO DetailTrx
                      (
                        TrxId,
                        ProdukId,
                        Qty,
                        BuyPrice,
                        SellPrice
                      )
                      VALUES
                      (
                        @trx,
                        @produk,
                        @qty,
                        @buy,
                        @sell
                      )";

                SqlCommand cmd =
                    new SqlCommand(query, Connection.conn);

                cmd.Parameters.AddWithValue(
                    "@trx",
                    transactionID
                );

                cmd.Parameters.AddWithValue(
                    "@produk",
                    row["ProductID"]
                );

                cmd.Parameters.AddWithValue(
                    "@qty",
                    row["Qty"]
                );

                cmd.Parameters.AddWithValue(
                    "@buy",
                    0
                );

                cmd.Parameters.AddWithValue(
                    "@sell",
                    row["Price"]
                );

                cmd.ExecuteNonQuery();
            }

            Connection.conn.Close();
        }
    }
}