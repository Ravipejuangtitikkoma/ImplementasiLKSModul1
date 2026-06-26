using Ekspedisi.Models;
using Microsoft.EntityFrameworkCore;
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
    public partial class UcLogin : UserControl
    {
        public UcLogin()
        {
            InitializeComponent();
            txtPassword.PasswordChar = '*';
        }



        private void btnLogin_Click(object sender, EventArgs e)
        {


            /*
            using (SqlConnection con = Koneksi.GetConnection())
            {
                try
                {
                    con.Open();

                    // Query untuk cek user
                    string query = "SELECT Role FROM Users WHERE Username = @User AND Password = @Pass";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@User", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@Pass", txtPassword.Text);

                    object result = cmd.ExecuteScalar();//ExcetuScalar itu mengamvil nilai 

                    if (result != null)
                    {
                        string userRole = result.ToString();
                        MessageBox.Show($"Berhasil Login sebagai ${userRole}!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Paket.Instance.SetupMenu(userRole);     
                    }
                    else
                    {
                        MessageBox.Show("Username atau Password salah!", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }


                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }

            }
            */
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Username dan password tidka boleh Kosong ", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Cek ke Database menggunakan Entity Framework
            using (var db= new EkspedisiProvinsiDbContext())
            {   
                try
                {
                    // Mencari user yang Username dan Password-nya cocok dan jika ada yang cocok nanti kita akan ambil kolom rolenya
                    var user = db.Users.FirstOrDefault(u => u.Username == txtUsername.Text && u.Password == txtPassword.Text);
                    if(user != null)
                    {
                        // Jika ketemu (tidak null), ambil Role-nya
                        string userRole = user.Role;
                        MessageBox.Show($"Berhasil Login sebagai {userRole}!","Sukses",MessageBoxButtons.OK,MessageBoxIcon.Information);
                        MainForm.Instance.SetupMenu(userRole);

                    }
                    else
                    {
                        // Jika null berarti kombinasi username & password salah
                        MessageBox.Show("Username atau Password salah!", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }catch(Exception Ex)
                {
                    MessageBox.Show("Error saat login:" + Ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UcLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
