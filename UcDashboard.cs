using Ekspedisi.Models;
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

namespace Ekspedisi
{
    public partial class UcDashboard : UserControl
    {
        public UcDashboard()
        {
            InitializeComponent();
        }

        private void UcDashboard_Load(object sender, EventArgs e)
        {
            using (var db= new EkspedisiProvinsiDbContext())
            {
                try {
                    //con.Open();

                    //SqlCommand cmdUser = new SqlCommand("SELECT COUNT(*) FROM Users", con);
                    //lblTotalUser.Text = cmdUser.ExecuteScalar().ToString();

                    //SqlCommand cmdShipment = new SqlCommand("SELECT COUNT(*) FROM Shipments", con);
                    //lblTotalShipment.Text = cmdShipment.ExecuteScalar().ToString();

                    //SqlCommand cmdCourier = new SqlCommand("SELECT COUNT(*) FROM Couriers", con);
                    //lblTotalCourier.Text = cmdCourier.ExecuteScalar().ToString();


                    // Fungsi .Count() akan otomatis diterjemahkan menjadi 
                    // SELECT COUNT(*) oleh Entity Framework di belakang layar

                    lblTotalUser.Text = db.Users.Count().ToString();
                    lblTotalShipment.Text = db.Shipments.Count().ToString();
                    lblTotalCourier.Text = db.Couriers.Count().ToString();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error memuat dashboard: " + ex.Message);
                } 
            }
        }
    }
}
