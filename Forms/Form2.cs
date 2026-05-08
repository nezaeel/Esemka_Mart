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

    public partial class MemberForm : Form
    {
        string mode = "";

        void LoadData()
        {
            Connection.conn.Open();

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Member",
                Connection.conn
            );

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvMember.DataSource = dt;

            Connection.conn.Close();

            dgvMember.AllowUserToAddRows = false;
            dgvMember.ReadOnly = true;
            dgvMember.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        void SetDefault()
        {
            tbMemberID.Enabled = false;
            tbName.Enabled = false;
            tbEmail.Enabled = false;
            tbHandphone.Enabled = false;
            dtExpired.Enabled = false;

            btnInsert.Enabled = true;
            btnUpdate.Enabled = true;

            btnSave.Enabled = false;
            btnCancel.Enabled = false;
        }

        void ClearForm()
        {
            tbMemberID.Clear();
            tbName.Clear();
            tbEmail.Clear();
            tbHandphone.Clear();
            dtExpired.Value = DateTime.Now.AddYears(1);
        }

        void EnableForm()
        {
            tbName.Enabled = true;
            tbEmail.Enabled = true;
            tbHandphone.Enabled = true;
            dtExpired.Enabled = true;

            btnInsert.Enabled = false;
            btnUpdate.Enabled = false;

            btnSave.Enabled = true;
            btnCancel.Enabled = true;
        }

        public MemberForm()
        {
            InitializeComponent();
        }

        private void MemberForm_Load(object sender, EventArgs e)
        {
            LoadData();
            SetDefault();
        }

        private void dgvMember_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                tbMemberID.Text =
                    dgvMember.Rows[e.RowIndex].Cells[0].Value.ToString();

                tbName.Text =
                    dgvMember.Rows[e.RowIndex].Cells[1].Value.ToString();

                tbEmail.Text =
                    dgvMember.Rows[e.RowIndex].Cells[2].Value.ToString();

                tbHandphone.Text =
                    dgvMember.Rows[e.RowIndex].Cells[3].Value.ToString();

                dtExpired.Value =
                    Convert.ToDateTime(
                        dgvMember.Rows[e.RowIndex].Cells[4].Value
                    );
            }
        }

        void GenerateID()
        {
            Connection.conn.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT TOP 1 MemberId FROM Member ORDER BY MemberId DESC",
                Connection.conn
            );

            object result = cmd.ExecuteScalar();

            if (result == null)
            {
                tbMemberID.Text =
                    "M" +
                    DateTime.Now.Year +
                    "00001";
            }
            else
            {
                string id = result.ToString();

                int number = int.Parse(id.Substring(5)) + 1;

                tbMemberID.Text =
                    "M" +
                    DateTime.Now.Year +
                    number.ToString("00000");
            }

            Connection.conn.Close();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            mode = "insert";

            ClearForm();

            EnableForm();

            GenerateID();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            mode = "update";

            EnableForm();
        }

        bool Validation()
        {
            if (
                tbName.Text == "" ||
                tbEmail.Text == "" ||
                tbHandphone.Text == ""
            )
            {
                MessageBox.Show("All data must be filled");
                return false;
            }

            if (!tbHandphone.Text.All(char.IsDigit))
            {
                MessageBox.Show("Phone number must be numeric");
                return false;
            }

            if (
                tbHandphone.Text.Length < 10 ||
                tbHandphone.Text.Length > 12
)
            {
                MessageBox.Show("Phone number must be 10-12 digits");
                return false;
            }
        

            if (dtExpired.Value <= DateTime.Now)
            {
                MessageBox.Show(
                    "Expiry date must greater than today"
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
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Member VALUES(@id,@name,@email,@phone,@expired)",
                    Connection.conn
                );

                cmd.Parameters.AddWithValue("@id", tbMemberID.Text);
                cmd.Parameters.AddWithValue("@name", tbName.Text);
                cmd.Parameters.AddWithValue("@email", tbEmail.Text);
                cmd.Parameters.AddWithValue("@phone", tbHandphone.Text);
                cmd.Parameters.AddWithValue("@expired", dtExpired.Value);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Insert Success");
            }
            else
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Member SET Name=@name, Email=@email, Handphone=@phone, Expired=@expired WHERE MemberId=@id",
                    Connection.conn
                );

                cmd.Parameters.AddWithValue("@id", tbMemberID.Text);
                cmd.Parameters.AddWithValue("@name", tbName.Text);
                cmd.Parameters.AddWithValue("@email", tbEmail.Text);
                cmd.Parameters.AddWithValue("@phone", tbHandphone.Text);
                cmd.Parameters.AddWithValue("@expired", dtExpired.Value);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Update Success");
            }

            Connection.conn.Close();

            LoadData();

            SetDefault();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            

            ClearForm();
            SetDefault();
            mode = "";
        }

    }
}
