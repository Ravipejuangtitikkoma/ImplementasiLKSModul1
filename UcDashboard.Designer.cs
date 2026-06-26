namespace Ekspedisi
{
    partial class UcDashboard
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lblTotalUser = new Label();
            lblTotalShipment = new Label();
            lblTotalCourier = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 15.75F);
            label1.Location = new Point(136, 97);
            label1.Name = "label1";
            label1.Size = new Size(118, 25);
            label1.TabIndex = 0;
            label1.Text = "Total User";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 15.75F);
            label2.Location = new Point(291, 97);
            label2.Name = "label2";
            label2.Size = new Size(170, 25);
            label2.TabIndex = 1;
            label2.Text = "Total Shipment";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 15.75F);
            label3.Location = new Point(490, 97);
            label3.Name = "label3";
            label3.Size = new Size(148, 25);
            label3.TabIndex = 2;
            label3.Text = "Total Courier";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(278, 9);
            label4.Name = "label4";
            label4.Size = new Size(207, 32);
            label4.TabIndex = 3;
            label4.Text = "DASHBOARD";
            // 
            // lblTotalUser
            // 
            lblTotalUser.AutoSize = true;
            lblTotalUser.Font = new Font("Calisto MT", 14.25F);
            lblTotalUser.Location = new Point(181, 138);
            lblTotalUser.Name = "lblTotalUser";
            lblTotalUser.Size = new Size(20, 22);
            lblTotalUser.TabIndex = 4;
            lblTotalUser.Text = "0";
            // 
            // lblTotalShipment
            // 
            lblTotalShipment.AutoSize = true;
            lblTotalShipment.Font = new Font("Calisto MT", 14.25F);
            lblTotalShipment.Location = new Point(367, 138);
            lblTotalShipment.Name = "lblTotalShipment";
            lblTotalShipment.Size = new Size(20, 22);
            lblTotalShipment.TabIndex = 5;
            lblTotalShipment.Text = "0";
            // 
            // lblTotalCourier
            // 
            lblTotalCourier.AutoSize = true;
            lblTotalCourier.Font = new Font("Calisto MT", 14.25F);
            lblTotalCourier.Location = new Point(557, 138);
            lblTotalCourier.Name = "lblTotalCourier";
            lblTotalCourier.Size = new Size(20, 22);
            lblTotalCourier.TabIndex = 6;
            lblTotalCourier.Text = "0";
            // 
            // UcDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblTotalCourier);
            Controls.Add(lblTotalShipment);
            Controls.Add(lblTotalUser);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "UcDashboard";
            Size = new Size(800, 426);
            Load += UcDashboard_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblTotalUser;
        private Label lblTotalShipment;
        private Label lblTotalCourier;
    }
}
