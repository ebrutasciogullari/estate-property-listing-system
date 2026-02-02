using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DataBaseProject
{
    public partial class Favorites : Form
    {
        string userRole;
        public Favorites(string role)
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

            SqlCommand cnn = new SqlCommand("select * from estate_listing.favorites", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

        }
        private void btnDisplay_Click(object sender, EventArgs e)
        {
            display();
        }

        private void Favorites_Load(object sender, EventArgs e)
        {
            display();
        }
        private bool IsDuplicateFavorite(int estateID, int buyerID)
        {
            using (SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;"))
            {
                con.Open();
                string query = "SELECT COUNT(*) FROM estate_listing.favorites WHERE estate_ID = @estateID and buyer_ID = @buyerID ";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@estateID", estateID);
                cmd.Parameters.AddWithValue("@buyerID", buyerID);

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        private bool ValidateInput(out int estateID, out int buyerID )
        {

            estateID = 0;
            buyerID = 0;

            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                !dateTimePicker1.Checked)

            {
                MessageBox.Show("Please fill in all fields.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }


            if (!int.TryParse(textBox1.Text, out estateID) ||
                !int.TryParse(textBox2.Text, out buyerID))

            {
                MessageBox.Show("Please enter valid number for IDs.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out int estateID,out int buyerID))
                return;
            

            if (IsDuplicateFavorite(estateID, buyerID))
            {
                MessageBox.Show("An estate with the same ID or address already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;"))
                {
                    con.Open();

                    SqlCommand cnn = new SqlCommand("insert into estate_listing.favorites values(@estateID,@buyerID,@favDate)", con);
                    cnn.Parameters.AddWithValue("@estateID", int.Parse(textBox1.Text));
                    cnn.Parameters.AddWithValue("@buyerID", int.Parse(textBox2.Text));
                    cnn.Parameters.AddWithValue("@favDate", dateTimePicker1.Value);

                    cnn.ExecuteNonQuery();
                    con.Close();
                }

                display();
                MessageBox.Show("Record Added Successfully", "Add", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Something went wrong. Please try again. *check existence of FK", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();
            SqlCommand cnn = new SqlCommand("update estate_listing.favorites  set fav_date = @favDate where  estate_ID = @estateID and buyer_ID = @buyerID", con);

            cnn.Parameters.AddWithValue("@estateID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@buyerID", int.Parse(textBox2.Text));
            cnn.Parameters.AddWithValue("@favDate", dateTimePicker1.Value);

            cnn.ExecuteNonQuery();
            con.Close();
            display();
            MessageBox.Show("Record Updated Successfully", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBox1.Text = row.Cells["estate_ID"].Value.ToString();
                textBox2.Text = row.Cells["buyer_ID"].Value.ToString();
                if (DateTime.TryParse(row.Cells["fav_date"].Value.ToString(), out DateTime contractDate))
                {
                    dateTimePicker1.Value = contractDate;
                }
                else
                {
                    MessageBox.Show("Invalid date format in selected row.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {


            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();

            SqlCommand cnn = new SqlCommand("DELETE FROM estate_listing.favorites WHERE estate_ID = @estateID and buyer_ID = @buyerID", con);
            cnn.Parameters.AddWithValue("@estateId", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@buyerID", int.Parse(textBox2.Text));
            cnn.ExecuteNonQuery();

            con.Close();
            display();
            MessageBox.Show("Record Deleted Successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    
    }
}
