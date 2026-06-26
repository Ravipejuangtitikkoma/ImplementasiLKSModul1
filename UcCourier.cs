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
using static System.Net.Mime.MediaTypeNames;

namespace Ekspedisi
{
    public partial class UcCourier : UserControl
    {

        int selectedId = 0; //unutk menyimpan id Kourir yang dimiliki
        public UcCourier()
        {
            InitializeComponent();
        }

        private void UcCourier_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        public void LoadData()
        {
            using (var db = new EkspedisiProvinsiDbContext())
            {
                try
                {
                    //con.Open();

                    //// Mengambil semua data dari tabel Couriers[cite: 1]
                    //SqlDataAdapter da = new SqlDataAdapter("SELECT ID, Nama, No_hp, Wilayah FROM Couriers", con);
                    //DataTable dt = new DataTable();
                    //da.Fill(dt);

                    //dataGridView1.DataSource = dt;
                    ////dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    ///

                    dataGridView1.DataSource = db.Couriers.ToList();
                    dataGridView1.Columns["Shipments"].Visible = false;
                    

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error memuat data kurir: " + ex.Message);
                }


            }
        }


        public void Cleardata()
        {
            txtNama.Clear();
            txtNoHp.Clear();
            txtWilayah.Clear();
            selectedId = 0;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Cek agar tidak error saat baris kosong yang paling bawah (new row) diklik
                if (row.Cells["ID"].Value != null &&row.Cells["ID"].Value != DBNull.Value)
                {
                    selectedId = Convert.ToInt32(row.Cells["ID"].Value);
                    txtNama.Text = row.Cells["Nama"].Value?.ToString();
                    txtNoHp.Text = row.Cells["NoHp"].Value?.ToString();
                    txtWilayah.Text = row.Cells["Wilayah"].Value?.ToString();
                }
                else
                {
                    MessageBox.Show("Data baris ini kosong.");
                    Cleardata(); // Bersihkan form
                                 // Hentikan eksekusi agar tidak lanjut membaca txtNama dll yang akan menyebabkan error
                }
                
                
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {

            using (var db = new EkspedisiProvinsiDbContext())
            {
                //const.Open();

                var kurirBaru = new Courier
                {
                    Nama = txtNama.Text,
                    NoHp = txtNoHp.Text,
                    Wilayah = txtWilayah.Text
                };

                //SqlCommand cmd = new SqlCommand(@"INSERT INTO Couriers(Nama,No_Hp,Wilayah) VALUES(@Nama,@No_Hp,@Wilayah)", con);
                //cmd.Parameters.AddWithValue("@Nama", txtNama.Text);
                //cmd.Parameters.AddWithValue("@No_Hp", txtNoHp.Text);
                //cmd.Parameters.AddWithValue("@Wilayah", txtWilayah.Text);
                //cmd.ExecuteNonQuery();// arti dari nonquery adalah tidak mengembalika data apa apa dan tidak menampilkan data

                db.Couriers.Add(kurirBaru); // ini untuk tambahkan ke databasenya
                db.SaveChanges();// dan ini unutk excetu

                MessageBox.Show("Data kurir berhasil ditambahkan !");
                LoadData();
                Cleardata(); // Memanggil fungsi bersihkan form setelah simpan
            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) { MessageBox.Show("pilih data dulu di tabel"); return; }

            using (var db = new EkspedisiProvinsiDbContext())
            {
                //con.Open();

                //SqlCommand cmd = new SqlCommand(@"UPDATE Couriers SET Nama=@Nama, No_Hp=@No_Hp, Wilayah=@Wilayah WHERE ID=@ID",con);
                //cmd.Parameters.AddWithValue("@Nama", txtNama.Text);
                //cmd.Parameters.AddWithValue("@No_Hp", txtNoHp.Text);
                //cmd.Parameters.AddWithValue("@Wilayah", txtWilayah.Text);
                //cmd.Parameters.AddWithValue("@ID", selectedId);
                //cmd.ExecuteNonQuery();

                try
                {
                    //cari berdarkan id menggunakan perintah sql 


                    var kurir = db.Couriers.Find(selectedId);

                    if (kurir != null)
                    {
                        kurir.Nama = txtNama.Text;
                        kurir.NoHp = txtNoHp.Text;
                        kurir.Wilayah = txtWilayah.Text;

                        db.SaveChanges();

                        MessageBox.Show("Data berhasil di Perbarui");
                        LoadData();
                        Cleardata(); // Memanggil fungsi bersihkan form setelah simpan

                    }


                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error data : " + ex.Message);
                }

            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) { MessageBox.Show("Pilih data dulu yang ingin di hapus"); return; }

            if (MessageBox.Show("Yakin hapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (var db = new EkspedisiProvinsiDbContext())
                {
                    try
                    {
                        //con.Open();
                        //SqlCommand cmd = new SqlCommand(@"DELETE FROM Couriers WHERE ID=@ID", con);
                        //cmd.Parameters.AddWithValue("@ID", selectedId);
                        //cmd.ExecuteNonQuery();

                        var kurir = db.Couriers.Find(selectedId);

                        if (kurir != null)
                        {
                            db.Couriers.Remove(kurir);
                            db.SaveChanges();

                            MessageBox.Show("Data Kurir Berhasil Dihapus!");
                            LoadData();
                            Cleardata(); // Memanggil fungsi bersihkan form setelah simpan

                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }


                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Cleardata();
        }

        
    }
}
