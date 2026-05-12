namespace Pág_de_Login_em_C_
{
    public partial class Form1 : Form
    {
        private string username = "admin", password = "123";
        public Form1()
        {
            InitializeComponent();

        }
        private bool isvalid()
        {
            if (string.IsNullOrEmpty(txtusername.Text))
            {
                MessageBox.Show("Enter Username", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (string.IsNullOrEmpty(txtpassword.Text))
            {
                MessageBox.Show("Enter Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        private void btnlogin_Click(object sender, EventArgs e)
        {
            if (isvalid())
            {
                if (txtusername.Text == "Admin" && txtpassword.Text == "123")
                {
                    MessageBox.Show("Login Successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dashboard dashboard = new dashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Credentials", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void linksignup_Click(object sender, EventArgs e)
        {
            Signup telaCadastro = new Signup();
            telaCadastro.Show();
            this.Hide();
        }
        private void checkshowpasword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkpassword.Checked)
            {
                txtpassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtpassword.UseSystemPasswordChar = true;
            }
        }

        private void Label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnlogin_Click_1(object sender, EventArgs e)
        {
            if (isvalid())
            {
                if (txtusername.Text == "Admin" && txtpassword.Text == "123")
                {
                    MessageBox.Show("Login Successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dashboard dashboard = new dashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Credentials", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void checkpassword_CheckedChanged(object sender, EventArgs e)
        {
           txtpassword.UseSystemPasswordChar = !checkpassword.Checked;

        }
    }
}
