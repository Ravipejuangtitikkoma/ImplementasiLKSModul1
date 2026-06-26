namespace Ekspedisi
{
    partial class UcCourier
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            txtNama = new TextBox();
            txtNoHp = new TextBox();
            txtWilayah = new TextBox();
            btnSimpan = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            button4 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(22, 189);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(751, 218);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
       
            // 
            // txtNama
            // 
            txtNama.Location = new Point(194, 84);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(120, 23);
            txtNama.TabIndex = 1;
            // 
            // txtNoHp
            // 
            txtNoHp.Location = new Point(342, 84);
            txtNoHp.Name = "txtNoHp";
            txtNoHp.Size = new Size(120, 23);
            txtNoHp.TabIndex = 2;
            // 
            // txtWilayah
            // 
            txtWilayah.Location = new Point(484, 84);
            txtWilayah.Name = "txtWilayah";
            txtWilayah.Size = new Size(120, 23);
            txtWilayah.TabIndex = 3;
            // 
            // btnSimpan
            // 
            btnSimpan.Location = new Point(235, 135);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(95, 30);
            btnSimpan.TabIndex = 4;
            btnSimpan.Text = "Simpan";
            btnSimpan.UseVisualStyleBackColor = true;
            btnSimpan.Click += btnSimpan_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(352, 135);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(95, 30);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(467, 135);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(95, 30);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // button4
            // 
            button4.Font = new Font("Tahoma", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.Location = new Point(322, 3);
            button4.Name = "button4";
            button4.Size = new Size(155, 47);
            button4.TabIndex = 7;
            button4.Text = "Kurir";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(235, 66);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 8;
            label1.Text = "Nama";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(382, 66);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 9;
            label2.Text = "No Hp";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(523, 66);
            label3.Name = "label3";
            label3.Size = new Size(49, 15);
            label3.TabIndex = 10;
            label3.Text = "Wilayah";
            // 
            // UcCourier
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button4);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnSimpan);
            Controls.Add(txtWilayah);
            Controls.Add(txtNoHp);
            Controls.Add(txtNama);
            Controls.Add(dataGridView1);
            Name = "UcCourier";
            Size = new Size(800, 426);
            Load += UcCourier_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private TextBox txtNama;
        private TextBox txtNoHp;
        private TextBox txtWilayah;
        private Button btnSimpan;
        private Button btnUpdate;
        private Button btnDelete;
        private Button button4;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
