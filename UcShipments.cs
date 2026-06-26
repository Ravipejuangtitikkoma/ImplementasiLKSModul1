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
    public partial class UcShipments : UserControl
    {
        int selectedId = 0;
        public UcShipments()
        {
            InitializeComponent();
        }

        private void UcShipments_Load(object sender, EventArgs e)
        {
            LoadComboBoxKurir();
            LoadData();
        }

        public void LoadComboBoxKurir()
        {
            using (var db = new EkspedisiProvinsiDbContext())
            {
                var kurirList = db.Couriers.ToList();

                cbKurir.DataSource = kurirList;
                cbKurir.DisplayMember = "Nama";
                cbKurir.ValueMember = "Id";
            }
        }


        public void LoadData()
        {
            using (var db = new EkspedisiProvinsiDbContext())
            {
                try
                {
                    //con.Open();

                    //string query = @"
                    //    SELECT s.ID, s.Nama_Penerima, s.Status, c.Nama AS Nama_Kurir
                    //    FROM Shipments s
                    //    LEFT JOIN Couriers c ON s.Courier_ID = c.ID";

                    //SqlDataAdapter da = new SqlDataAdapter(query, con);
                    //DataTable dt = new DataTable();
                    //da.Fill(dt);

                    //dataGridView1.DataSource = dt;
                    //dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    var data = db.Shipments.Select(s => new
                    {
                        Id = s.Id,
                        Resi = s.Resi,
                        NamaPenerima = s.NamaPenerima, // Sesuaikan jika di modelmu namanya Nama_Penerima
                        Status = s.Status,
                        CourierId = s.CourierId,
                        NamaKurir = s.Courier.Nama
                    }).ToList();

                    dataGridView1.DataSource = data;

                    // Sembunyikan kolom ID agar tabel rapi
                    dataGridView1.Columns["Id"].Visible = false;
                    dataGridView1.Columns["CourierId"].Visible = false;


                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error pada data Shiments karena : " + ex.Message);
                }
            }
        }

        private void Cleardata()
        {
            txtResi.Clear(); txtPenerima.Clear();
            cbStatus.SelectedIndex = -1; cbKurir.SelectedIndex = -1;
            selectedId = 0;
        }

        private void btnSImpan_Click(object sender, EventArgs e)
        {
            if (cbKurir.SelectedValue == null) { MessageBox.Show("silakan pilih kurir "); return; }
            using (var db = new EkspedisiProvinsiDbContext())
            {
                try
                {
                    var newShipment = new Shipment
                    {
                        Resi = txtResi.Text,
                        NamaPenerima = txtPenerima.Text,
                        Status = cbStatus.Text,
                        CourierId = Convert.ToInt32(cbKurir.SelectedValue)// mengabil ID dari ComboBox
                    };

                    db.Shipments.Add(newShipment);
                    db.SaveChanges();

                    MessageBox.Show("Pengiriman berhasil ditambahkan!");
                    LoadData();
                    Cleardata();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal Menyimpan data : " + ex.Message);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) { MessageBox.Show("silahkan pilih data yang akan ada update "); return; }

            using (var db = new EkspedisiProvinsiDbContext())
            {
                try
                {
                    var dataId = db.Shipments.Find(selectedId);

                    if (dataId != null)
                    {
                        dataId.Resi = txtResi.Text;
                        dataId.NamaPenerima = txtPenerima.Text;
                        dataId.Status = cbStatus.Text;
                        dataId.CourierId = Convert.ToInt32(cbKurir.SelectedValue);

                        db.SaveChanges();
                        MessageBox.Show("data berhasil di update");

                        LoadData();
                        Cleardata();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal mengubah data: " + ex.Message);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) { MessageBox.Show("silahkan pilih data yang akan ada hapus "); return; }

            if (MessageBox.Show("apakah anda yakin ingin menghapus ?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (var db = new EkspedisiProvinsiDbContext())
                {
                    try
                    {


                        var dataid = db.Shipments.Find(selectedId);
                        db.Shipments.Remove(dataid);
                        db.SaveChanges();
                        MessageBox.Show("data berhasil dihapus");

                        LoadData();
                        Cleardata();

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Gagal mengubah data: " + ex.Message);
                    }
                }
            }



        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Cleardata();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                // Cek nama kolom ID-nya. Ganti "UserId" jika di class EF-mu namanya berbeda
                if (row.Cells["Id"].Value != null && row.Cells["ID"].Value != DBNull.Value)
                {
                    selectedId = Convert.ToInt32(row.Cells["Id"].Value);
                    txtResi.Text = row.Cells["Resi"].Value?.ToString();
                    txtPenerima.Text = row.Cells["NamaPenerima"].Value?.ToString();
                    cbStatus.Text = row.Cells["Status"].Value?.ToString();

                    cbKurir.SelectedValue = row.Cells["CourierId"].Value?.ToString();
                }
                else
                {
                    MessageBox.Show("Data baris ini kosong.");
                    LoadData();
                }
            }
        }
    }
}
