using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DataBaseProject
{
    public partial class Buyer : Form
    {
        string userRole;
        public Buyer(string role)

        {
            InitializeComponent();
            userRole = role;
            ApplyRolePermissions();
        }
        private void ApplyRolePermissions()
        {
            if (userRole == "buyer")
            {
                btnAdd.Hide();
                btnDelete.Hide();
                btnUpdate.Hide();
            }
            else if (userRole == "admin")
            {

            }
            else if (userRole == "agent")
            {
                btnAdd.Hide();
                btnDelete.Hide();
                btnUpdate.Hide();
            }

            else if (userRole == "owner")
            {
                btnAdd.Hide();
                btnDelete.Hide();
                btnUpdate.Hide();
            }

        }
        private void display()
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();

            SqlCommand cnn = new SqlCommand("select * from estate_listing.buyer", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

        }
        private bool IsDuplicateBuyer(int buyerID)
        {
            using (SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;"))
            {
                con.Open();
                string query = "SELECT COUNT(*) FROM estate_listing.buyer WHERE buyer_ID = @buyerID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@buyerID", buyerID);


                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        private bool ValidateInput(out int buyerID)
        {

            buyerID = 0;


            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text) ||
                string.IsNullOrWhiteSpace(textBox6.Text))

            {
                MessageBox.Show("Please fill in all fields.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }


            if (!int.TryParse(textBox1.Text, out buyerID))

            {
                MessageBox.Show("Please enter valid number for ID.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }
        private void btnDisplay_Click(object sender, EventArgs e)
        {
            display();
        }

        private void Buyer_Load(object sender, EventArgs e)
        {
            display();  
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBox1.Text = row.Cells["buyer_ID"].Value.ToString();
                textBox2.Text = row.Cells["buyer_name"].Value.ToString();
                textBox3.Text = row.Cells["buyer_surname"].Value.ToString();
                textBox4.Text = row.Cells["buyer_adress"].Value.ToString();
                textBox5.Text = row.Cells["buyer_number"].Value.ToString();
                textBox6.Text = row.Cells["buyer_networth"].Value.ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out int buyerID))
                return;

            if (IsDuplicateBuyer(buyerID))
            {
                MessageBox.Show("A buyer with the same ID already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;"))
            {
                con.Open();

                SqlCommand cnn = new SqlCommand("insert into estate_listing.buyer values(@buyerID,@buyerName,@buyerSurname,@buyerAdress,@buyerNumber,@buyerNetworth)", con);
                cnn.Parameters.AddWithValue("@buyerID", int.Parse(textBox1.Text));
                cnn.Parameters.AddWithValue("@buyerName", textBox2.Text);
                cnn.Parameters.AddWithValue("@buyerSurname", textBox3.Text);
                cnn.Parameters.AddWithValue("@buyerAdress", textBox4.Text);
                cnn.Parameters.AddWithValue("@buyerNumber", textBox5.Text);
                cnn.Parameters.AddWithValue("@buyerNetworth", textBox6.Text);

                cnn.ExecuteNonQuery();
                con.Close();
            }
            display();
            MessageBox.Show("Record Added Successfully", "Add", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();
            SqlCommand cnn = new SqlCommand("update estate_listing.buyer  set buyer_name = @buyerName,buyer_surname = @buyerSurname,buyer_adress = @buyerAdress,buyer_number = @buyerNumber, buyer_networth = @buyerNetworth where  buyer_ID = @buyerID", con);

            cnn.Parameters.AddWithValue("@buyerID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@buyerName", textBox2.Text);
            cnn.Parameters.AddWithValue("@buyerSurname", textBox3.Text);
            cnn.Parameters.AddWithValue("@buyerAdress", textBox4.Text);
            cnn.Parameters.AddWithValue("@buyerNumber", textBox5.Text);
            cnn.Parameters.AddWithValue("@buyerNetworth", textBox6.Text);

            cnn.ExecuteNonQuery();
            con.Close();
            display();
            MessageBox.Show("Record Updated Successfully", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
                con.Open();


                SqlCommand cnn = new SqlCommand("delete estate_listing.buyer where buyer_ID=@buyerID", con);
                cnn.Parameters.AddWithValue("@buyerID", int.Parse(textBox1.Text));
                cnn.ExecuteNonQuery();

                con.Close();
                display();
                MessageBox.Show("Record Deleted Successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Something went wrong. Check FKs. Try again", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
