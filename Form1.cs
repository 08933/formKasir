namespace loginkasirform
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lblUsername_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // contoh login sederhana
            if (txtUsername.Text == "chelsya" && txtPassword.Text == "123")
            {
                Form2 kasir = new Form2();
                kasir.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Username atau Password salah!",
                                "Login Gagal",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
    }
}
