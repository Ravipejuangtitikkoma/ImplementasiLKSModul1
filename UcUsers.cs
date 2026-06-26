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
    public partial class UcUsers : UserControl
    {
        int selectedId = 0;
        public UcUsers()
        {
            InitializeComponent();
        }

        private void UcUsers_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        public void LoadData()
        {
            using (var db = new EkspedisiProvinsiDbContext())
            {
                try
                {

                    dataGridView1.DataSource = db.Users.ToList();


                    //con.Open();

                    //SqlDataAdapter da = new SqlDataAdapter("SELECT User_ID, Username, Role FROM Users", con);
                    //DataTable dt = new DataTable();
                    //da.Fill(dt);
                    //dataGridView1.DataSource = dt;
                    //dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error memuat data user: " + ex.Message);
                }

                ClearData();

            }
        }

        private void ClearData()
        {
            txtUsername.Clear(); txtPassword.Clear(); cbRole.SelectedIndex = -1; selectedId = 0; // maksud dari -1 kalau di winform yaitu "tidak ada item yang dipilih".ini berlaku di comcoBox 
        }


        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                // Cek nama kolom ID-nya. Ganti "UserId" jika di class EF-mu namanya berbeda
                if (row.Cells["UserId"].Value != null && row.Cells["UserId"].Value != DBNull.Value)
                {
                    selectedId = Convert.ToInt32(row.Cells["UserId"].Value);
                    txtUsername.Text = row.Cells["Username"].Value?.ToString();
                    txtPassword.Text = row.Cells["Password"].Value?.ToString();
                    cbRole.Text = row.Cells["Role"].Value?.ToString();
                }
                else
                {
                    MessageBox.Show("Data baris ini kosong.");
                    ClearData();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            cbRole.Text = "";
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || cbRole.Text == "")
            {
                MessageBox.Show("Username dan Role tidak boleh kosong!");
                return;
            }

            using (var db= new EkspedisiProvinsiDbContext())
            {
                var newdata = new User
                {
                    Username = txtUsername.Text,
                    Password = txtPassword.Text,
                    Role = cbRole.Text,
                };

                db.Users.Add(newdata);
                db.SaveChanges();
                MessageBox.Show("data berhasil dibuat ");
                LoadData();
                ClearData();
            }


            //using (SqlConnection con = Koneksi.GetConnection())
            //{
            //    con.Open();
            //    SqlCommand cmd = new SqlCommand(@"INSERT INTO Users(Username, Password, Role) Values (@user, @pass, @role)", con);
            //    cmd.Parameters.AddWithValue("@user", txtUsername.Text);
            //    cmd.Parameters.AddWithValue("@pass", txtPassword.Text);
            //    cmd.Parameters.AddWithValue("@role", cbRole.Text);
            //    cmd.ExecuteNonQuery();
            //    MessageBox.Show("User berhasil disimpan");
            //    LoadData();

            //}
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if(selectedId == 0) { MessageBox.Show("pilih dulu user yang ingin di update"); return; }

            using(var db= new EkspedisiProvinsiDbContext())
            {
                try
                {

                    var byId = db.Users.Find(selectedId);

                    if(byId != null)
                    {
                        byId.Username = txtUsername.Text;
                        byId.Password = txtPassword.Text;
                        byId.Role = cbRole.Text;
                        db.SaveChanges();

                        MessageBox.Show("Data berhasil di Update");
                        LoadData() ;
                        ClearData();
                        
                    }


                }catch(Exception Ex)
                {
                    MessageBox.Show("Data Error : " + Ex.Message);
                }
            }
             

            //using (SqlConnection con = Koneksi.GetConnection())
            //{
            //    con.Open();
            //    SqlCommand cmd = new SqlCommand(@"UPDATE Users SET Username=@user, Password=@pass, Role=@role, WHERE User_ID=@ID",con);
            //    cmd.Parameters.AddWithValue("@user", txtUsername.Text);
            //    cmd.Parameters.AddWithValue("@pass", txtPassword.Text);
            //    cmd.Parameters.AddWithValue("@role", cbRole.Text);
            //    cmd.Parameters.AddWithValue("@ID", selectedId);

            //    cmd.ExecuteNonQuery();
            //    MessageBox.Show("data berhasil di Update");
            //    LoadData();

            //}
        }

        //ini  s
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) return;
            if(MessageBox.Show("apakah anda yakin ingin menghapus file ini ?","Konfirmasi",MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (var db = new EkspedisiProvinsiDbContext())
                {
                    try
                    {
                        var byId = db.Users.Find(selectedId);
                        if (byId != null)
                        {
                            db.Users.Remove(byId);
                            db.SaveChanges();
                            MessageBox.Show("Data berhasil di Hapus");
                            LoadData();
                            ClearData();
                        }
                    }
                    catch(Exception Ex)
                    {
                        MessageBox.Show("Error : " + Ex.Message);
                    }
                    
                    

                    
                    //con.Open();
                    //SqlCommand cmd = new SqlCommand("DELETE FROM Users WHERE User_ID=@ID", con);
                    //cmd.Parameters.AddWithValue("@ID", selectedId);
                    //cmd.ExecuteNonQuery();
                    //MessageBox.Show("User Berhasil Dihapus!"); LoadData();
                }
            }
            
        }
    }
}

