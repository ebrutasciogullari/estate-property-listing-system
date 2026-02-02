    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;

    namespace DataBaseProject
    {
        public partial class Main : Form
        {
            string userRole;

        Estate estate;
        Owner owner;
        Buyer buyer;
        Agent agent;
        Contract contract;
        Favorites favorites;
        Dashboard dashboard;
        Advanced advanced;
        SusActivity susActivity;
        public Main(string role)
            {
                InitializeComponent();
                userRole = role;
                ApplyRolePermissions();
            estate = new Estate(userRole);
            owner = new Owner(userRole);
            buyer = new Buyer(userRole);
            agent = new Agent(userRole);
            contract = new Contract(userRole);
            favorites = new Favorites(userRole);
            dashboard = new Dashboard();
            advanced = new Advanced();
            susActivity = new SusActivity();


        }
            private void ApplyRolePermissions()
            {
                if (userRole == "buyer")
                {
                    userRole = "buyer";
                    button5.Hide();
                    button2.Hide();
                    button3.Hide();
                    button9.Hide();
             
                }
                else if (userRole == "admin")
                {
                
                }
                else if (userRole == "agent")
                {
                    button2.Hide();
                    button3.Hide();
                }

                else if (userRole == "owner")
                {
                    button2.Hide();
                    button3.Hide();
                    button4.Hide();
                 

            }

        }
       
       
     
            private void button1_Click(object sender, EventArgs e)
            {
                closeAll();
               
                estate.Show();
            }

            private void button2_Click(object sender, EventArgs e)
            {
                closeAll();
                owner.Show();
            }

            private void button3_Click(object sender, EventArgs e)
            {
                closeAll();
                buyer.Show();
            }

            private void button4_Click(object sender, EventArgs e)
            {
                closeAll();
                agent.Show();
            }

            private void button5_Click(object sender, EventArgs e)
            {
                closeAll();
                contract.Show();
            }

            private void button6_Click(object sender, EventArgs e)
            {
                closeAll();
                favorites.Show();
            }

            private void button7_Click(object sender, EventArgs e)
            {
                closeAll();
                dashboard.Show();
            }

            private void button8_Click(object sender, EventArgs e)
            {
                closeAll();
                advanced.Show();
            }
            private void closeAll()
            {
                estate.Hide();
                owner.Hide();
                buyer.Hide();
                agent.Hide();
                contract.Hide();
                favorites.Hide();
                dashboard.Hide();
                advanced.Hide();
            susActivity.Hide();
            }

        private void button9_Click(object sender, EventArgs e)
        {
            susActivity.Show();
        }

        private void Main_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
    }
