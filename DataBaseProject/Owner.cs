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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DataBaseProject
{
    public partial class Owner : Form
    {
        string userRole;
        public Owner(string role)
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

            SqlCommand cnn = new SqlCommand("select * from estate_listing.owner", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

        }
        private bool IsDuplicateOwner(int ownerID)
        {
            using (SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;"))
            {
                con.Open();
                string query = "SELECT COUNT(*) FROM estate_listing.owner WHERE owner_ID = @ownerID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ownerID", ownerID);
               

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        private bool ValidateInput(out int ownerID)
        {
           
            ownerID = 0;


            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text))
               
            {
                MessageBox.Show("Please fill in all fields.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }


            if (!int.TryParse(textBox1.Text, out ownerID))
                
            {
                MessageBox.Show("Please enter valid number for ID.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out int ownerID))
                return;

            if (IsDuplicateOwner(ownerID))
            {
                MessageBox.Show("An owner with the same ID already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;"))
            {
                con.Open();

                SqlCommand cnn = new SqlCommand("insert into estate_listing.owner values(@ownerID,@ownerName,@ownerSurname,@ownerAdress,@ownerNumber)", con);
                cnn.Parameters.AddWithValue("@ownerID", int.Parse(textBox1.Text));
                cnn.Parameters.AddWithValue("@ownerName", textBox2.Text);
                cnn.Parameters.AddWithValue("@ownerSurname", textBox3.Text);
                cnn.Parameters.AddWithValue("@ownerAdress", textBox4.Text);
                cnn.Parameters.AddWithValue("@ownerNumber", textBox5.Text);
                
                cnn.ExecuteNonQuery();
                con.Close();
            }
            display();
            MessageBox.Show("Record Added Successfully", "Add", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Owner_Load(object sender, EventArgs e)
        {
            display();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            display();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBox1.Text = row.Cells["owner_ID"].Value.ToString();
                textBox2.Text = row.Cells["owner_name"].Value.ToString();
                textBox3.Text = row.Cells["owner_surname"].Value.ToString();
                textBox4.Text = row.Cells["owner_adress"].Value.ToString();
                textBox5.Text = row.Cells["owner_number"].Value.ToString();
             
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();
            SqlCommand cnn = new SqlCommand("update estate_listing.owner  set owner_name = @ownerName,owner_surname = @ownerSurname,owner_adress = @ownerAdress,owner_number = @ownerNumber where  owner_ID = @ownerID", con);
          
            cnn.Parameters.AddWithValue("@ownerID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@ownerName", textBox2.Text);
            cnn.Parameters.AddWithValue("@ownerSurname", textBox3.Text);
            cnn.Parameters.AddWithValue("@ownerAdress", textBox4.Text);
            cnn.Parameters.AddWithValue("@ownerNumber", textBox5.Text);
         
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

                SqlCommand deleteProperties = new SqlCommand("DELETE FROM estate_listing.estate_property WHERE owner_ID = @ownerID", con);
                deleteProperties.Parameters.AddWithValue("@ownerID", int.Parse(textBox1.Text));
                deleteProperties.ExecuteNonQuery();

                SqlCommand cnn = new SqlCommand("delete estate_listing.owner where owner_ID=@ownerID", con);
                cnn.Parameters.AddWithValue("@ownerID", int.Parse(textBox1.Text));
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

        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void panelLeft_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelLeft_Paint_1(object sender, PaintEventArgs e)
        {

        }
    }
}
