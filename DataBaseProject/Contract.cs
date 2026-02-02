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
    public partial class Contract : Form
    {
        string userRole;
        public Contract(string role)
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

            SqlCommand cnn = new SqlCommand("select * from estate_listing.contract", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

        }
        private void btnDisplay_Click(object sender, EventArgs e)
        {
          display();
        }

        private void Contract_Load(object sender, EventArgs e)
        {
            display();
        }
        private bool IsDuplicateContract(int contractID)
        {
            using (SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;"))
            {
                con.Open();
                string query = "SELECT COUNT(*) FROM estate_listing.contract WHERE contract_ID = @contractID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@contractID", contractID);


                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        private bool ValidateInput(out int contractID)
        {

            contractID = 0;


            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                 !dateTimePicker1.Checked)

            {
                MessageBox.Show("Please fill in all fields.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }


            if (!int.TryParse(textBox1.Text, out contractID))

            {
                MessageBox.Show("Please enter valid number for ID.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if(!ValidateInput(out int contractID))
                return;

            if (IsDuplicateContract(contractID))
            {
                MessageBox.Show("A contract with the same ID already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;"))
            {
                con.Open();

                SqlCommand cnn = new SqlCommand("insert into estate_listing.contract values(@contractID,@estateID,@buyerID,@agentID,@contractDate)", con);
                cnn.Parameters.AddWithValue("@contractID", int.Parse(textBox1.Text));
                cnn.Parameters.AddWithValue("@estateID", int.Parse( textBox2.Text));
                cnn.Parameters.AddWithValue("@buyerID", int.Parse (textBox3.Text));
                cnn.Parameters.AddWithValue("@agentID", int.Parse (textBox4.Text));
                cnn.Parameters.AddWithValue("@contractDate", dateTimePicker1.Value);

                cnn.ExecuteNonQuery();
                con.Close();
            }
            display();
            MessageBox.Show("Record Added Successfully", "Add", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.CustomFormat = "dd/MM/yyyy";
        }

        private void dateTimePicker1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                dateTimePicker1.CustomFormat = "";
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBox1.Text = row.Cells["contract_ID"].Value.ToString();
                textBox2.Text = row.Cells["estate_ID"].Value.ToString();
                textBox3.Text = row.Cells["buyer_ID"].Value.ToString();
                textBox4.Text = row.Cells["agent_ID"].Value.ToString();
                if (DateTime.TryParse(row.Cells["contract_date"].Value.ToString(), out DateTime contractDate))
                {
                    dateTimePicker1.Value = contractDate;
                }
                else
                {
                    MessageBox.Show("Invalid date format in selected row.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();
            SqlCommand cnn = new SqlCommand("update estate_listing.contract  set estate_ID = @estateID,buyer_ID = @buyerID,agent_ID = @agentID, contract_date = @contractDate where  contract_ID = @contractID", con);

            cnn.Parameters.AddWithValue("@contractID", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@estateID", int.Parse(textBox2.Text));
            cnn.Parameters.AddWithValue("@buyerID", int.Parse(textBox3.Text));
            cnn.Parameters.AddWithValue("@agentID", int.Parse(textBox4.Text));
            cnn.Parameters.AddWithValue("@contractDate", dateTimePicker1.Value);

            cnn.ExecuteNonQuery();
            con.Close();
            display();
            MessageBox.Show("Record Updated Successfully", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();


            SqlCommand cnn = new SqlCommand("delete estate_listing.contract where contract_ID=@contractID", con);
            cnn.Parameters.AddWithValue("@contractID", int.Parse(textBox1.Text));
            cnn.ExecuteNonQuery();

            con.Close();
            display();
            MessageBox.Show("Record Deleted Successfully", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void panelLeft_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
    
}
