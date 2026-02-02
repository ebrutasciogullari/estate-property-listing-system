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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            display();
            display1();
            display2();
            display3();
            display4();
            display5();

        }
        private void display()
        {

            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM estate_listing.estate_property", con);
            Int32 count = Convert.ToInt32(cmd.ExecuteScalar());
            if (count > 0)
            {
                estateCount.Text = Convert.ToString(count.ToString());
            }
            else
            {
                estateCount.Text = "0";
            }

            con.Close();

        }
        private void display1()
        {

            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM estate_listing.owner", con);
            Int32 count = Convert.ToInt32(cmd.ExecuteScalar());
            if (count > 0)
            {
                ownerCount.Text = Convert.ToString(count.ToString());
            }
            else
            {
                ownerCount.Text = "0";
            }

            con.Close();

        }
        private void display2()
        {

            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM estate_listing.buyer", con);
            Int32 count = Convert.ToInt32(cmd.ExecuteScalar());
            if (count > 0)
            {
                buyerCount.Text = Convert.ToString(count.ToString());
            }
            else
            {
                buyerCount.Text = "0";
            }

            con.Close();

        }
        private void display3()
        {

            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM estate_listing.agent", con);
            Int32 count = Convert.ToInt32(cmd.ExecuteScalar());
            if (count > 0)
            {
                agentCount.Text = Convert.ToString(count.ToString());
            }
            else
            {
                agentCount.Text = "0";
            }

            con.Close();

        }
        private void display4()
        {

            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM estate_listing.contract", con);
            Int32 count = Convert.ToInt32(cmd.ExecuteScalar());
            if (count > 0)
            {
                contractCount.Text = Convert.ToString(count.ToString());
            }
            else
            {
                contractCount.Text = "0";
            }

            con.Close();

        }
        private void display5()
        {

            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM estate_listing.favorites", con);
            Int32 count = Convert.ToInt32(cmd.ExecuteScalar());
            if (count > 0)
            {
                favoriteCount.Text = Convert.ToString(count.ToString());
            }
            else
            {
                favoriteCount.Text = "0";
            }

            con.Close();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            display();
            display1();
            display2();
            display3();
            display4();
            display5();
        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Panel2_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void ownerCount_Click(object sender, EventArgs e)
        {

        }
    }
}
