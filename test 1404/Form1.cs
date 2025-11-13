using test_1404.Forms;
using Newtonsoft.Json;

namespace test_1404
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void vorodButton_Click(object sender, EventArgs e)
        {
            var lauotManagementForm = new LauotManagementForm();
            string username= userNameTextBox.Text;
            string password= passwordTextBox.Text;

            string pathuserpassword =Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Data","userpassword.json")
            if (!File.Exists(pathuserpassword))
            {
                MessageBox.Show("ایسگاه کردی فایلی نبود");
                return;

            }
            var liong = pathuserpassword.Where(item => item.UserName == username && item.Password == password).FirstOrDefault();
            if (liong != null) {

           // if (username == "admin" || password == "123")
            //{
                  lauotManagementForm.ShowDialog();
                   
              }
            else
            {
                MessageBox.Show("نام کاربری یا پسورد اشنباه است");
            }
        }
        
    }
}
