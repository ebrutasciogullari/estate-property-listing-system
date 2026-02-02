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

namespace DataBaseProject
{
    public partial class Agent : Form
    {
        string userRole;
        public Agent(string role)
        {
            InitializeComponent();
            comboBox1.SelectedItem = "active";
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

            SqlCommand cnn = new SqlCommand("select * from estate_listing.agent", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

        }
        private bool IsDuplicateOwner(int agentID)
        {
            using (SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;"))
            {
                con.Open();
                string query = "SELECT COUNT(*) FROM estate_listing.agent WHERE agent_ID = @agentID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@agentID", agentID);


                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        private bool ValidateInput(out int agentID)
        {

            agentID = 0;


            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text) ||
                comboBox1.SelectedItem == null ||
                string.IsNullOrWhiteSpace(comboBox1.SelectedItem.ToString()))

            {
                MessageBox.Show("Please fill in all fields.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }


            if (!int.TryParse(textBox1.Text, out agentID))

            {
                MessageBox.Show("Please enter valid number for ID.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out int agentID))
                return;
            if (IsDuplicateOwner(agentID))
            {
                MessageBox.Show("An agent with the same ID already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;"))
            {
                con.Open();

                SqlCommand cnn = new SqlCommand("insert into estate_listing.agent values(@agentID,@agentName,@agentSurname,@agentAdress,@agentNumber,@agentStatus)", con);
                cnn.Parameters.AddWithValue("@agentID", int.Parse(textBox1.Text));
                cnn.Parameters.AddWithValue("@agentName", textBox2.Text);
                cnn.Parameters.AddWithValue("@agentSurname", textBox3.Text);
                cnn.Parameters.AddWithValue("@agentAdress", textBox4.Text);
                cnn.Parameters.AddWithValue("@agentNumber", textBox5.Text);
                cnn.Parameters.AddWithValue("@agentStatus", comboBox1.SelectedItem.ToString());

                cnn.ExecuteNonQuery();
                con.Close();
            }
            display();
            MessageBox.Show("Record Added Successfully", "Add", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                textBox1.Text = row.Cells["agent_ID"].Value.ToString();
                textBox2.Text = row.Cells["agent_name"].Value.ToString();
                textBox3.Text = row.Cells["agent_surname"].Value.ToString();
                textBox4.Text = row.Cells["agent_adress"].Value.ToString();
                textBox5.Text = row.Cells["agent_number"].Value.ToString();
                comboBox1.SelectedItem = row.Cells["agent_status"].Value.ToString();

            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();
            SqlCommand cnn = new SqlCommand("update estate_listing.agent  set agent_name = @agentName,agent_surname = @agentSurname,agent_adress = @agentAdress,agent_number = @agentNumber, agent_status = @agentStatus where  agent_ID = @agentID", con);

            cnn.Parameters.AddWithValue("@agentID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@agentName", textBox2.Text);
            cnn.Parameters.AddWithValue("@agentSurname", textBox3.Text);
            cnn.Parameters.AddWithValue("@agentAdress", textBox4.Text);
            cnn.Parameters.AddWithValue("@agentNumber", textBox5.Text);
            cnn.Parameters.AddWithValue("@agentStatus", comboBox1.SelectedItem.ToString());

            cnn.ExecuteNonQuery();
            con.Close();
            display();
            MessageBox.Show("Record Updated Successfully", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();

            SqlCommand cnn = new SqlCommand("delete estate_listing.agent where agent_ID=@agentID", con);
            cnn.Parameters.AddWithValue("@agentID", int.Parse(textBox1.Text));
            cnn.ExecuteNonQuery();

            con.Close();
            display();
            MessageBox.Show("Record Deleted Successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Agent_Load(object sender, EventArgs e)
        {
            display();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();

            SqlCommand cnn = new SqlCommand(@"
   SELECT *
FROM estate_listing.agent
WHERE agent_status = 'active';", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();

            SqlCommand cnn = new SqlCommand(@"
   SELECT *
FROM estate_listing.agent
WHERE agent_status = 'nonactive';", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

            con.Close();
        }
    }
}
