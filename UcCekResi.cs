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
    public partial class UcCekResi : UserControl
    {
        public UcCekResi()
        {
            InitializeComponent();
        }

        private void UcCekResi_Load(object sender, EventArgs e)
        {

        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            //using (SqlConnection con = Koneksi.GetConnection())
            //{
            //    try
            //    {
            //        con.Open();

            //        string query = @"
            //               SELECT s.Nama_Penerima, s.Status, c.Nama as Nama_Kurir
            //               From Shipments s
            //               INNER JOIN Couriers c ON s.Courier_ID = c.ID
            //               WHERE s.Resi = @Resi";

            //        SqlCommand cmd = new SqlCommand(query, con);
            //        cmd.Parameters.AddWithValue("@Resi", txtResi.Text);

            //       using (SqlDataReader reader = cmd.ExecuteReader())
            //        {
            //            if (reader.Read())
            //            {
            //                lblNamaPenerima.Text = "Penerima: " + reader["Nama_Penerima"].ToString();
            //                lblStatus.Text = "Status: " + reader["Status"].ToString();
            //                lblNamaKurir.Text = "Kurir: " + reader["Nama_Kurir"].ToString();
            //            }
            //            else
            //            {
            //                MessageBox.Show("Data paket tidak ditemukan/Resi salah.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //                lblNamaPenerima.Text = "-";
            //                lblStatus.Text = "-";
            //                lblNamaKurir.Text = "-";
            //            }
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show("Error Database: " + ex.Message);
            //    }


            if (string.IsNullOrWhiteSpace(txtResi.Text))
            {
                MessageBox.Show("nomor resi tidak boleh kosong", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
                using(var db = new EkspedisiProvinsiDbContext())
                {
                try
                {
                    // ini yang menggantikan JOIN sebelumnya
                    var paket = db.Shipments
                        .Where(s => s.Resi == txtResi.Text)// ini ngecek apakah ada cocok resi yang kita inputkan dengan yang ada di database
                        .Select(s => new // jika resi ketemu maka dia akan mengambil nama penerima dan status sesuai dengan resi yang kita inputkan
                        {
                            // Catatan: Ganti NamaPenerima menjadi Nama_Penerima jika di class EF-mu masih ada garis bawahnya
                            NamaPenerima = s.NamaPenerima, 
                            Status = s.Status,
                            NamaKurir = s.Courier.Nama // Langsung tarik nama dari tabel Courier yang berelasi
                        })
                        .FirstOrDefault(); //// Mengambil 1 data pertama yang cocok, atau null jika tidak ada

                    if(paket != null)
                    {
                        lblNamaPenerima.Text = "Penerima: " + paket.NamaPenerima;
                        lblStatus.Text = "Status : " + paket.Status;
                        lblNamaKurir.Text = "Nama Kurir : " + paket.NamaKurir;
                    }
                    else
                    {
                        MessageBox.Show("Data paket tidak ditemukan / Resi salah.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        lblNamaPenerima.Text = "-";
                        lblStatus.Text = "-";
                        lblNamaKurir.Text = "-";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error Database: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }
            
        }
    }
}

