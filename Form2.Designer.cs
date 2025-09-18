namespace loginkasirform
{
    partial class Form2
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpMenu = new GroupBox();
            numJumlahMinuman = new NumericUpDown();
            numJumlahMakanan = new NumericUpDown();
            lblMinuman = new Label();
            cmbMinuman = new ComboBox();
            cmbMakanan = new ComboBox();
            lblMakanan = new Label();
            grpHarga = new GroupBox();
            txtSubTotalMinuman = new TextBox();
            txtSubTotalMakanan = new TextBox();
            lblTotal = new Label();
            lblBayar = new Label();
            lblKembali = new Label();
            txtTotal = new TextBox();
            txtBayar = new TextBox();
            txtKembalii = new TextBox();
            btnProses = new Button();
            btnClear = new Button();
            label1 = new Label();
            txtKasir = new TextBox();
            grpMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numJumlahMinuman).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numJumlahMakanan).BeginInit();
            grpHarga.SuspendLayout();
            SuspendLayout();
            Controls.Add(txtTotal);
            // 
            // grpMenu
            // 
            grpMenu.Controls.Add(numJumlahMinuman);
            grpMenu.Controls.Add(numJumlahMakanan);
            grpMenu.Controls.Add(lblMinuman);
            grpMenu.Controls.Add(cmbMinuman);
            grpMenu.Controls.Add(cmbMakanan);
            grpMenu.Controls.Add(lblMakanan);
            grpMenu.Location = new Point(29, 48);
            grpMenu.Name = "grpMenu";
            grpMenu.Size = new Size(345, 195);
            grpMenu.TabIndex = 0;
            grpMenu.TabStop = false;
            grpMenu.Text = "Daftar Makanan dan Minuman";
            grpMenu.Enter += grpMenu_Enter;
            // 
            // numJumlahMinuman
            // 
            numJumlahMinuman.Location = new Point(133, 139);
            numJumlahMinuman.Name = "numJumlahMinuman";
            numJumlahMinuman.Size = new Size(150, 27);
            numJumlahMinuman.TabIndex = 10;
            numJumlahMinuman.ValueChanged += numJumlahMinuman_ValueChanged;
            // 
            // numJumlahMakanan
            // 
            numJumlahMakanan.Location = new Point(133, 67);
            numJumlahMakanan.Name = "numJumlahMakanan";
            numJumlahMakanan.Size = new Size(150, 27);
            numJumlahMakanan.TabIndex = 2;
            numJumlahMakanan.ValueChanged += numJumlahMakanan_ValueChanged;
            // 
            // lblMinuman
            // 
            lblMinuman.AutoSize = true;
            lblMinuman.Location = new Point(15, 105);
            lblMinuman.Name = "lblMinuman";
            lblMinuman.Size = new Size(103, 20);
            lblMinuman.TabIndex = 1;
            lblMinuman.Text = "Pilih Minuman";
            // 
            // cmbMinuman
            // 
            cmbMinuman.FormattingEnabled = true;
            cmbMinuman.Location = new Point(133, 105);
            cmbMinuman.Name = "cmbMinuman";
            cmbMinuman.Size = new Size(187, 28);
            cmbMinuman.TabIndex = 1;
            cmbMinuman.SelectedIndexChanged += cmbMinuman_SelectedIndexChanged;
            // 
            // cmbMakanan
            // 
            cmbMakanan.FormattingEnabled = true;
            cmbMakanan.Location = new Point(133, 33);
            cmbMakanan.Name = "cmbMakanan";
            cmbMakanan.Size = new Size(187, 28);
            cmbMakanan.TabIndex = 1;
            cmbMakanan.SelectedIndexChanged += cmbMakanan_SelectedIndexChanged;
            // 
            // lblMakanan
            // 
            lblMakanan.AutoSize = true;
            lblMakanan.Location = new Point(15, 33);
            lblMakanan.Name = "lblMakanan";
            lblMakanan.Size = new Size(101, 20);
            lblMakanan.TabIndex = 1;
            lblMakanan.Text = "Pilih Makanan";
            // 
            // grpHarga
            // 
            grpHarga.Controls.Add(txtSubTotalMinuman);
            grpHarga.Controls.Add(txtSubTotalMakanan);
            grpHarga.Location = new Point(410, 48);
            grpHarga.Name = "grpHarga";
            grpHarga.Size = new Size(359, 125);
            grpHarga.TabIndex = 1;
            grpHarga.TabStop = false;
            grpHarga.Text = "Total Harga";
            // 
            // txtSubTotalMinuman
            // 
            txtSubTotalMinuman.Location = new Point(25, 70);
            txtSubTotalMinuman.Name = "txtSubTotalMinuman";
            txtSubTotalMinuman.Size = new Size(254, 27);
            txtSubTotalMinuman.TabIndex = 1;
            // 
            // txtSubTotalMakanan
            // 
            txtSubTotalMakanan.Location = new Point(25, 34);
            txtSubTotalMakanan.Name = "txtSubTotalMakanan";
            txtSubTotalMakanan.Size = new Size(254, 27);
            txtSubTotalMakanan.TabIndex = 0;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(419, 244);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(42, 20);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "Total";
            // 
            // lblBayar
            // 
            lblBayar.AutoSize = true;
            lblBayar.Location = new Point(419, 284);
            lblBayar.Name = "lblBayar";
            lblBayar.Size = new Size(46, 20);
            lblBayar.TabIndex = 3;
            lblBayar.Text = "Bayar";
            // 
            // lblKembali
            // 
            lblKembali.AutoSize = true;
            lblKembali.Location = new Point(419, 325);
            lblKembali.Name = "lblKembali";
            lblKembali.Size = new Size(64, 20);
            lblKembali.TabIndex = 4;
            lblKembali.Text = "Kembali";
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(484, 244);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(144, 27);
            txtTotal.TabIndex = 5;
            // 
            // txtBayar
            // 
            txtBayar.Location = new Point(484, 284);
            txtBayar.Name = "txtBayar";
            txtBayar.Size = new Size(144, 27);
            txtBayar.TabIndex = 6;
            txtBayar.TextChanged += txtBayar_TextChanged;
            // 
            // txtKembalii
            // 
            txtKembalii.Location = new Point(484, 322);
            txtKembalii.Name = "txtKembalii";
            txtKembalii.Size = new Size(144, 27);
            txtKembalii.TabIndex = 7;
            // 
            // btnProses
            // 
            btnProses.Location = new Point(484, 369);
            btnProses.Name = "btnProses";
            btnProses.Size = new Size(94, 29);
            btnProses.TabIndex = 8;
            btnProses.Text = "PROSES";
            btnProses.UseVisualStyleBackColor = true;
            btnProses.Click += btnProses_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(595, 369);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 9;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(46, 280);
            label1.Name = "label1";
            label1.Size = new Size(41, 20);
            label1.TabIndex = 10;
            label1.Text = "Kasir";
            // 
            // txtKasir
            // 
            txtKasir.Location = new Point(93, 280);
            txtKasir.Name = "txtKasir";
            txtKasir.Size = new Size(125, 27);
            txtKasir.TabIndex = 11;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtKasir);
            Controls.Add(label1);
            Controls.Add(btnClear);
            Controls.Add(btnProses);
            Controls.Add(txtKembalii);
            Controls.Add(txtBayar);
            Controls.Add(txtTotal);
            Controls.Add(lblKembali);
            Controls.Add(lblBayar);
            Controls.Add(lblTotal);
            Controls.Add(grpHarga);
            Controls.Add(grpMenu);
            Name = "Form2";
            Text = "Form2";
            grpMenu.ResumeLayout(false);
            grpMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numJumlahMinuman).EndInit();
            ((System.ComponentModel.ISupportInitialize)numJumlahMakanan).EndInit();
            grpHarga.ResumeLayout(false);
            grpHarga.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpMenu;
        private ComboBox cmbMinuman;
        private ComboBox cmbMakanan;
        private Label lblMakanan;
        private Label lblMinuman;
        private GroupBox grpHarga;
        private TextBox txtSubTotalMinuman;
        private TextBox txtSubTotalMakanan;
        private Label lblTotal;
        private Label lblBayar;
        private Label lblKembali;
        private TextBox txtTotal;
        private TextBox txtBayar;
        private TextBox txtKembalii;
        private Button btnProses;
        private Button btnClear;
        private NumericUpDown numJumlahMakanan;
        private NumericUpDown numJumlahMinuman;
        private Label label1;
        private TextBox txtKasir;
    }
}