namespace WinFormsApp9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.SuspendLayout();
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            // ตรวจสอบชื่อและรหัสผ่าน
            if (txtUsername.Text == "admin" && txtPassword.Text == "1234")
            {
                MessageBox.Show("เข้าสู่ระบบสำเร็จ!", "ยินดีด้วย");
            }
            else
            {
                MessageBox.Show("ไม่มีผู้ใช้ดังกล่าวในระบบ", "แจ้งเตือน");
            }
        }
    }
}
