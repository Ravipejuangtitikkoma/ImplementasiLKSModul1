namespace Ekspedisi
{
    partial class UcShipments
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
            label1 = new Label();
            label2 = new Label();
            txtResi = new TextBox();
            txtPenerima = new TextBox();
            cbStatus = new ComboBox();
            cbKurir = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnSImpan = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(25, 214);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(743, 209);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(138, 87);
            label1.Name = "label1";
            label1.Size = new Size(28, 15);
            label1.TabIndex = 1;
            label1.Text = "Resi";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(257, 87);
            label2.Name = "label2";
            label2.Size = new Size(92, 15);
            label2.TabIndex = 2;
            label2.Text = "Nama Penerima";
            // 
            // txtResi
            // 
            txtResi.Location = new Point(86, 105);
            txtResi.Name = "txtResi";
            txtResi.Size = new Size(121, 23);
            txtResi.TabIndex = 3;
            // 
            // txtPenerima
            // 
            txtPenerima.Location = new Point(246, 105);
            txtPenerima.Name = "txtPenerima";
            txtPenerima.Size = new Size(121, 23);
            txtPenerima.TabIndex = 4;
            // 
            // cbStatus
            // 
            cbStatus.FormattingEnabled = true;
            cbStatus.Items.AddRange(new object[] { "Dikirim", "Dalam Perjalanan", "Diterima" });
            cbStatus.Location = new Point(398, 105);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(121, 23);
            cbStatus.TabIndex = 5;
            // 
            // cbKurir
            // 
            cbKurir.FormattingEnabled = true;
            cbKurir.Location = new Point(547, 105);
            cbKurir.Name = "cbKurir";
            cbKurir.Size = new Size(121, 23);
            cbKurir.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(439, 87);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 7;
            label3.Text = "Status";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(594, 87);
            label4.Name = "label4";
            label4.Size = new Size(32, 15);
            label4.TabIndex = 8;
            label4.Text = "Kurir";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(319, 14);
            label5.Name = "label5";
            label5.Size = new Size(139, 33);
            label5.TabIndex = 9;
            label5.Text = "Shipments";
            // 
            // btnSImpan
            // 
            btnSImpan.Location = new Point(177, 155);
            btnSImpan.Name = "btnSImpan";
            btnSImpan.Size = new Size(87, 34);
            btnSImpan.TabIndex = 10;
            btnSImpan.Text = "Simpan";
            btnSImpan.UseVisualStyleBackColor = true;
            btnSImpan.Click += btnSImpan_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(292, 155);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(87, 34);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(398, 155);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(87, 34);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(506, 155);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(87, 34);
            btnClear.TabIndex = 13;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // UcShipments
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnSImpan);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(cbKurir);
            Controls.Add(cbStatus);
            Controls.Add(txtPenerima);
            Controls.Add(txtResi);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "UcShipments";
            Size = new Size(800, 426);
            Load += UcShipments_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private TextBox txtResi;
        private TextBox txtPenerima;
        private ComboBox cbStatus;
        private ComboBox cbKurir;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnSImpan;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
    }
}
