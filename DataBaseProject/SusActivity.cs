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
    public partial class SusActivity : Form
    {
        public SusActivity()
        {
            InitializeComponent();
        }

        private void SusActivity_Load(object sender, EventArgs e)
        {


            display();

    }
        private void display()
        {
            SqlConnection con = new SqlConnection(@"Data Source=YUJIN\SQLEXPRESS;Initial Catalog=estate;Integrated Security=True;");
            con.Open();

            SqlCommand cnn = new SqlCommand(@"SELECT 
    b.buyer_ID,
    b.buyer_name,
    b.buyer_networth,
    ep.estate_ID,
    ep.estate_price AS estate_price,
    c.contract_ID,
    (ep.estate_price / NULLIF( b.buyer_networth, 0)) AS price_to_networth_ratio
FROM 
    estate_listing.contract c
JOIN 
    estate_listing.buyer b ON c.buyer_ID = b.buyer_ID
JOIN 
    estate_listing.estate_property ep ON c.estate_ID = ep.estate_ID
WHERE 
    ep.estate_price >=  b.buyer_networth * 5
ORDER BY 
    price_to_networth_ratio DESC;", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            display();
        }
    }
}
