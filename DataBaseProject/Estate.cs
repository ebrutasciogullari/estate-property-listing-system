using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace DataBaseProject
{
    public partial class Estate : Form
    {
        string userRole;
        public Estate(string role)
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
        private void label7_Click(object sender, EventArgs e)
        {

        }
        private void display()
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();

            SqlCommand cnn = new SqlCommand("select * from estate_listing.estate_property", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

        }
        private bool ValidateInput(out int estateID, out decimal estatePrice, out decimal estateSquare, out int ownerID)
        {
            estateID = 0;
            estatePrice = 0;
            estateSquare = 0;
            ownerID = 0;

           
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

          
            if (!int.TryParse(textBox1.Text, out estateID) ||
                !decimal.TryParse(textBox2.Text, out estatePrice) ||
                !decimal.TryParse(textBox3.Text, out estateSquare) ||
                !int.TryParse(textBox6.Text, out ownerID))
            {
                MessageBox.Show("Please enter valid numeric values for ID, Price, Square, and Owner ID.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }
        private bool IsDuplicateEstate(int estateID, string estateAdress)
        {
            using (SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;"))
            {
                con.Open();
                string query = "SELECT COUNT(*) FROM estate_listing.estate_property WHERE estate_ID = @estateID OR estate_adress = @estateAdress";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@estateID", estateID);
                cmd.Parameters.AddWithValue("@estateAdress", estateAdress);

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        private void btnDisplay_Click(object sender, EventArgs e)
        {
            display();

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out int estateID, out decimal estatePrice, out decimal estateSquare, out int ownerID))
                return;
            string estateAdress = textBox4.Text;

            if (IsDuplicateEstate(estateID, estateAdress))
            {
                MessageBox.Show("An estate with the same ID or address already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;"))
            {
                con.Open();

                SqlCommand cnn = new SqlCommand("insert into estate_listing.estate_property values(@estateID,@estatePrice,@estateSquare,@estateAdress,@estateStatus,@ownerID)", con);
                cnn.Parameters.AddWithValue("@estateID", int.Parse(textBox1.Text));
                cnn.Parameters.AddWithValue("@estatePrice", decimal.Parse(textBox2.Text));
                cnn.Parameters.AddWithValue("@estateSquare", decimal.Parse(textBox3.Text));
                cnn.Parameters.AddWithValue("@estateAdress", textBox4.Text);
                cnn.Parameters.AddWithValue("@estateStatus", textBox5.Text);
                cnn.Parameters.AddWithValue("@ownerID", int.Parse(textBox6.Text));
                cnn.ExecuteNonQuery();
                con.Close();
            }
            display();
            MessageBox.Show("Record Added Successfully", "Add", MessageBoxButtons.OK, MessageBoxIcon.Information);
            

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();

            SqlCommand cnn = new SqlCommand("delete estate_listing.estate_property where estate_ID=@estateID", con);
            cnn.Parameters.AddWithValue("@estateID", int.Parse(textBox1.Text));

            cnn.ExecuteNonQuery();
            con.Close();
            display();
            MessageBox.Show("Record Deleted Successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();

            SqlCommand cnn = new SqlCommand("update estate_listing.estate_property set estate_price = @estatePrice,estate_square = @estateSquare,estate_adress = @estateAdress,estate_status = @estateStatus,owner_ID = @ownerID where  estate_ID=@estateID", con);
            cnn.Parameters.AddWithValue("@estateID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@estatePrice", decimal.Parse(textBox2.Text));
            cnn.Parameters.AddWithValue("@estateSquare", decimal.Parse(textBox3.Text));
            cnn.Parameters.AddWithValue("@estateAdress", textBox4.Text);
            cnn.Parameters.AddWithValue("@estateStatus", textBox5.Text);
            cnn.Parameters.AddWithValue("@ownerID", int.Parse(textBox6.Text));
            cnn.ExecuteNonQuery();
            con.Close();
            display();
            MessageBox.Show("Record Updated Successfully", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
        }

        private void Estate_Load(object sender, EventArgs e)
        {
            display();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBox1.Text = row.Cells["estate_ID"].Value.ToString();
                textBox2.Text = row.Cells["estate_price"].Value.ToString();
                textBox3.Text = row.Cells["estate_square"].Value.ToString();
                textBox4.Text = row.Cells["estate_adress"].Value.ToString();
                textBox5.Text = row.Cells["estate_status"].Value.ToString();
                textBox6.Text = row.Cells["owner_ID"].Value.ToString();
            }
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2TextBox5_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
