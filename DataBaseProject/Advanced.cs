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
    public partial class Advanced : Form
    {
        public Advanced()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();

            SqlCommand cnn = new SqlCommand(@"
    SELECT 
        o.owner_ID,
        o.owner_name,
        o.owner_surname,
        COUNT(c.contract_ID) AS total_contracts
    FROM 
        estate_listing.owner o
    JOIN 
        estate_listing.estate_property ep ON o.owner_ID = ep.owner_ID
    JOIN 
        estate_listing.contract c ON ep.estate_ID = c.estate_ID
    GROUP BY 
        o.owner_ID, o.owner_name, o.owner_surname
    ORDER BY 
        total_contracts DESC;", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

            con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();
            SqlCommand cnn = new SqlCommand(@"
    SELECT 
        o.owner_ID,
        o.owner_name,
        o.owner_surname,
        COUNT(c.contract_ID) AS total_contracts
    FROM 
        estate_listing.owner o
    JOIN 
        estate_listing.estate_property ep ON o.owner_ID = ep.owner_ID
    JOIN 
        estate_listing.contract c ON ep.estate_ID = c.estate_ID
    GROUP BY 
        o.owner_ID, o.owner_name, o.owner_surname
    ORDER BY 
        total_contracts ASC;", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

            con.Close();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();
            SqlCommand cnn = new SqlCommand(@"
    SELECT 
        ep.estate_ID,
        ep.estate_price,
        ep.estate_square,
        ep.estate_adress,
        c.contract_date,
        o.owner_name,
        o.owner_surname
    FROM 
        estate_listing.contract c
    JOIN 
        estate_listing.estate_property ep ON c.estate_ID = ep.estate_ID
    JOIN 
        estate_listing.owner o ON ep.owner_ID = o.owner_ID
    ORDER BY 
        c.contract_date DESC;", con);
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
    SELECT 
        ep.estate_ID,
        ep.estate_price,
        ep.estate_square,
        ep.estate_adress,
        c.contract_date,
        o.owner_name,
        o.owner_surname
    FROM 
        estate_listing.contract c
    JOIN 
        estate_listing.estate_property ep ON c.estate_ID = ep.estate_ID
    JOIN 
        estate_listing.owner o ON ep.owner_ID = o.owner_ID
    ORDER BY 
        c.contract_date ASC;", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

            con.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();
            SqlCommand cnn = new SqlCommand(@"
    SELECT 
        a.agent_ID,
        a.agent_name,
        a.agent_surname,
        COUNT(c.contract_ID) AS total_contracts
    FROM 
        estate_listing.agent a
    JOIN 
        estate_listing.contract c ON a.agent_ID = c.agent_ID
    GROUP BY 
        a.agent_ID, a.agent_name, a.agent_surname
    ORDER BY 
        total_contracts DESC;", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

            con.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();
            SqlCommand cnn = new SqlCommand(@"
    SELECT 
        a.agent_ID,
        a.agent_name,
        a.agent_surname,
        COUNT(c.contract_ID) AS total_contracts
    FROM 
        estate_listing.agent a
    JOIN 
        estate_listing.contract c ON a.agent_ID = c.agent_ID
    GROUP BY 
        a.agent_ID, a.agent_name, a.agent_surname
    ORDER BY 
        total_contracts ASC;", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

            con.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();
            SqlCommand cnn = new SqlCommand(@"
    SELECT 
        b.buyer_ID,
        b.buyer_name,
        b.buyer_surname,
        COUNT(c.contract_ID) AS total_purchases
    FROM 
        estate_listing.buyer b
    JOIN 
        estate_listing.contract c ON b.buyer_ID = c.buyer_ID
    GROUP BY 
        b.buyer_ID, b.buyer_name, b.buyer_surname
    ORDER BY 
        total_purchases DESC;", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

            con.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();
            SqlCommand cnn = new SqlCommand(@"
    SELECT 
        b.buyer_ID,
        b.buyer_name,
        b.buyer_surname,
        COUNT(c.contract_ID) AS total_purchases
    FROM 
        estate_listing.buyer b
    JOIN 
        estate_listing.contract c ON b.buyer_ID = c.buyer_ID
    GROUP BY 
        b.buyer_ID, b.buyer_name, b.buyer_surname
    ORDER BY 
        total_purchases ASC;", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

            con.Close();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();
            SqlCommand cnn = new SqlCommand(@"
    SELECT 
        ep.estate_ID,
        ep.estate_adress,
        ep.estate_price,
        COUNT(f.buyer_ID) AS total_favorites
    FROM 
        estate_listing.favorites f
    JOIN 
        estate_listing.estate_property ep ON f.estate_ID = ep.estate_ID
    GROUP BY 
        ep.estate_ID, ep.estate_adress, ep.estate_price
    ORDER BY 
        total_favorites DESC;", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

            con.Close();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();
            SqlCommand cnn = new SqlCommand(@"
    SELECT 
        ep.estate_ID,
        ep.estate_adress,
        ep.estate_price,
        COUNT(f.buyer_ID) AS total_favorites
    FROM 
        estate_listing.favorites f
    JOIN 
        estate_listing.estate_property ep ON f.estate_ID = ep.estate_ID
    GROUP BY 
        ep.estate_ID, ep.estate_adress, ep.estate_price
    ORDER BY 
        total_favorites ASC;", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

            con.Close();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();

            SqlCommand cnn = new SqlCommand(@"
    SELECT 
        ep.estate_ID,
        ep.estate_adress,
        ep.estate_price,
        ep.estate_square,
        o.owner_name,
        o.owner_surname
    FROM 
        estate_listing.estate_property ep
    JOIN 
        estate_listing.owner o ON ep.owner_ID = o.owner_ID
    WHERE 
        ep.estate_ID NOT IN (
            SELECT estate_ID FROM estate_listing.contract
        )
    ORDER BY 
        ep.estate_price DESC;", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

            con.Close();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();

            SqlCommand cnn = new SqlCommand(@"
    SELECT 
        ep.estate_ID,
        ep.estate_adress,
        ep.estate_price,
        COUNT(c.contract_ID) AS times_sold
    FROM 
        estate_listing.contract c
    JOIN 
        estate_listing.estate_property ep ON c.estate_ID = ep.estate_ID
    GROUP BY 
        ep.estate_ID, ep.estate_adress, ep.estate_price
    HAVING 
        COUNT(c.contract_ID) > 4
    ORDER BY 
        times_sold DESC;", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

            con.Close();
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }
    }
}
