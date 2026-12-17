namespace WinFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblJudul = new System.Windows.Forms.Label();
            this.lblAsal = new System.Windows.Forms.Label();
            this.tbAsal = new System.Windows.Forms.TextBox();
            this.lblTujuan = new System.Windows.Forms.Label();
            this.tbTujuan = new System.Windows.Forms.TextBox();
            this.lblBerat = new System.Windows.Forms.Label();
            this.tbBerat = new System.Windows.Forms.TextBox();
            this.rbPos = new System.Windows.Forms.RadioButton();
            this.rbJne = new System.Windows.Forms.RadioButton();
            this.rbTiki = new System.Windows.Forms.RadioButton();
            this.btnCekHarga = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.SuspendLayout();

            // lblJudul
            this.lblJudul.AutoSize = true;
            this.lblJudul.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular);
            this.lblJudul.Location = new System.Drawing.Point(, 18);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(156, 24);
            this.lblJudul.Text = "Developer Team Perfomance Tracker";

            // lblAsal
            this.lblAsal.AutoSize = true;
            this.lblAsal.Location = new System.Drawing.Point(20, 56);
            this.lblAsal.Name = "lblAsal";
            this.lblAsal.Size = new System.Drawing.Size(113, 13);
            this.lblAsal.Text = "Kota / Kabupaten Asal";

            // tbAsal
            this.tbAsal.Location = new System.Drawing.Point(23, 73);
            this.tbAsal.Name = "tbAsal";
            this.tbAsal.Size = new System.Drawing.Size(200, 20);
            this.tbAsal.TabIndex = 0;

            // lblTujuan
            this.lblTujuan.AutoSize = true;
            this.lblTujuan.Location = new System.Drawing.Point(20, 108);
            this.lblTujuan.Name = "lblTujuan";
            this.lblTujuan.Size = new System.Drawing.Size(126, 13);
            this.lblTujuan.Text = "Kota / Kabupaten Tujuan";

            // tbTujuan
            this.tbTujuan.Location = new System.Drawing.Point(23, 125);
            this.tbTujuan.Name = "tbTujuan";
            this.tbTujuan.Size = new System.Drawing.Size(200, 20);
            this.tbTujuan.TabIndex = 1;

            // lblBerat
            this.lblBerat.AutoSize = true;
            this.lblBerat.Location = new System.Drawing.Point(20, 160);
            this.lblBerat.Name = "lblBerat";
            this.lblBerat.Size = new System.Drawing.Size(65, 13);
            this.lblBerat.Text = "Berat (gram)";

            // tbBerat
            this.tbBerat.Location = new System.Drawing.Point(23, 177);
            this.tbBerat.Name = "tbBerat";
            this.tbBerat.Size = new System.Drawing.Size(200, 20);
            this.tbBerat.TabIndex = 2;

            // rbPos
            this.rbPos.AutoSize = true;
            this.rbPos.Checked = true;
            this.rbPos.Location = new System.Drawing.Point(38, 212);
            this.rbPos.Name = "rbPos";
            this.rbPos.Size = new System.Drawing.Size(47, 17);
            this.rbPos.TabIndex = 3;
            this.rbPos.TabStop = true;
            this.rbPos.Text = "POS";

            // rbJne
            this.rbJne.AutoSize = true;
            this.rbJne.Location = new System.Drawing.Point(101, 212);
            this.rbJne.Name = "rbJne";
            this.rbJne.Size = new System.Drawing.Size(45, 17);
            this.rbJne.TabIndex = 4;
            this.rbJne.Text = "JNE";

            // rbTiki
            this.rbTiki.AutoSize = true;
            this.rbTiki.Location = new System.Drawing.Point(162, 212);
            this.rbTiki.Name = "rbTiki";
            this.rbTiki.Size = new System.Drawing.Size(45, 17);
            this.rbTiki.TabIndex = 5;
            this.rbTiki.Text = "TIKI";

            // btnCekHarga
            this.btnCekHarga.Location = new System.Drawing.Point(23, 245);
            this.btnCekHarga.Name = "btnCekHarga";
            this.btnCekHarga.Size = new System.Drawing.Size(200, 25);
            this.btnCekHarga.TabIndex = 6;
            this.btnCekHarga.Text = "Cek Harga Layanan";
            this.btnCekHarga.UseVisualStyleBackColor = true;
            this.btnCekHarga.Click += new System.EventHandler(this.btnCekHarga_Click);

            // groupBox1
            this.groupBox1.Location = new System.Drawing.Point(255, 56);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(215, 214);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Detail Layanan";

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(495, 295);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnCekHarga);
            this.Controls.Add(this.rbTiki);
            this.Controls.Add(this.rbJne);
            this.Controls.Add(this.rbPos);
            this.Controls.Add(this.tbBerat);
            this.Controls.Add(this.lblBerat);
            this.Controls.Add(this.tbTujuan);
            this.Controls.Add(this.lblTujuan);
            this.Controls.Add(this.tbAsal);
            this.Controls.Add(this.lblAsal);
            this.Controls.Add(this.lblJudul);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblAsal;
        private System.Windows.Forms.TextBox tbAsal;
        private System.Windows.Forms.Label lblTujuan;
        private System.Windows.Forms.TextBox tbTujuan;
        private System.Windows.Forms.Label lblBerat;
        private System.Windows.Forms.TextBox tbBerat;
        private System.Windows.Forms.RadioButton rbPos;
        private System.Windows.Forms.RadioButton rbJne;
        private System.Windows.Forms.RadioButton rbTiki;
        private System.Windows.Forms.Button btnCekHarga;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}