using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace loginkasirform
{
    public partial class Form2 : Form
    {
        private readonly Dictionary<string, int> daftarHarga = new Dictionary<string, int>()
        {
            { "Nasi Goreng", 15000 },
            { "Mie Ayam", 12000 },
            { "Soto", 10000 },
            { "Es Teh", 5000 },
            { "Kopi", 7000 },
            { "Jus Jeruk", 8000 }
        };
        public Form2()
        {
            InitializeComponent();

            // isi ComboBox
            cmbMakanan.Items.AddRange(new string[] { "Nasi Goreng", "Mie Ayam", "Soto" });
            cmbMinuman.Items.AddRange(new string[] { "Es Teh", "Kopi", "Jus Jeruk" });

            // default jumlah = 1
            numJumlahMakanan.Value = 1;
            numJumlahMinuman.Value = 1;

            // nilai awal textbox
            txtSubTotalMakanan.Text = "0";
            txtSubTotalMinuman.Text = "0";
            txtTotal.Text = "0";
            txtKembalii.Text = "0";
        }

        private void grpMenu_Enter(object sender, EventArgs e)
        {

        }

        private void cmbMinuman_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (daftarHarga.ContainsKey(cmbMinuman.Text))
            {
                int harga = daftarHarga[cmbMinuman.Text];
                int jumlah = (int)numJumlahMinuman.Value;
                txtSubTotalMinuman.Text = (harga * jumlah).ToString();
                HitungTotal();
            }

        }

        private void numJumlahMakanan_ValueChanged(object sender, EventArgs e)
        {
            if (daftarHarga.ContainsKey(cmbMakanan.Text))
            {
                int harga = daftarHarga[cmbMakanan.Text];
                int jumlah = (int)numJumlahMakanan.Value;
                txtSubTotalMakanan.Text = (harga * jumlah).ToString();
                HitungTotal();
            }
        }

        private void numJumlahMinuman_ValueChanged(object sender, EventArgs e)
        {
            if (daftarHarga.ContainsKey(cmbMinuman.Text))
            {
                int harga = daftarHarga[cmbMinuman.Text];
                int jumlah = (int)numJumlahMinuman.Value;
                txtSubTotalMinuman.Text = (harga * jumlah).ToString();
                HitungTotal();
            }
        }

        private void cmbMakanan_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtBayar_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtBayar.Text, out int bayar) &&
                int.TryParse(txtTotal.Text, out int total))
            {
                int kembali = bayar - total;
                txtKembalii.Text = kembali.ToString();
            }
            else
            {
                txtKembalii.Text = "0";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbMakanan.SelectedIndex = -1;
            cmbMinuman.SelectedIndex = -1;
            numJumlahMakanan.Value = 1;
            numJumlahMinuman.Value = 1;
            txtSubTotalMakanan.Text = "0";
            txtSubTotalMinuman.Text = "0";
            txtTotal.Text = "0";
            txtBayar.Clear();
            txtKembalii.Text = "0";
            txtKasir.Clear();
        }

        private void btnProses_Click(object sender, EventArgs e)
        {
            string struk = $"Kasir: {txtKasir.Text}\n" +
                           $"Makanan: {cmbMakanan.Text} x {numJumlahMakanan.Value} = {txtSubTotalMakanan.Text}\n" +
                           $"Minuman: {cmbMinuman.Text} x {numJumlahMinuman.Value} = {txtSubTotalMinuman.Text}\n" +
                           $"Total: {txtTotal.Text}\n" +
                           $"Bayar: {txtBayar.Text}\n" +
                           $"Kembali: {txtKembalii.Text}";

            MessageBox.Show(struk, "Struk Penjualan", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

            private void HitungTotal()
            {
                int subtotalMakanan = int.TryParse(txtSubTotalMakanan.Text, out int m) ? m : 0;
                int subtotalMinuman = int.TryParse(txtSubTotalMinuman.Text, out int d) ? d : 0;

                int total = subtotalMakanan + subtotalMinuman;
                txtTotal.Text = total.ToString();
            }
        }
    }
