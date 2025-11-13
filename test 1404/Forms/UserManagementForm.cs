using BaseProjet.Models;
using BaseProjet.Services;
namespace test_1404.Forms
{
    public partial class UserManagementForm : Form
    {
        UserService userService = new UserService();
        User user = new User();
        public UserManagementForm()
        {
            InitializeComponent();
        }

        private void sabteUserButton_Click(object sender, EventArgs e)
        {
            user.FirstName = firstNameTextBox.Text;
            user.LastName = lastNameTextBox.Text;
            user.PhoeNumber = phoneNumberTextBox.Text;
            user.NationalCode = nationalCodTextBox.Text;
            user.Email = emailTextBox.Text;
            user.BarthDate = birthDateTextBox.Text;
            user.PostalCode = postalCodeTextBox.Text;
            
            userService.Add(user);
            FillDataGrid(userService.GetAll());
            resetForm();
        }

        public void resetForm()
        {
            firstNameTextBox.Text = null;
            lastNameTextBox.Text = null;
            phoneNumberTextBox.Text = null;
            nationalCodTextBox.Text = null;
            emailTextBox.Text = null;
            birthDateTextBox.Text = null;
            postalCodeTextBox.Text = null;
        }
        public void FillDataGrid(List<User> myUsers)
        {
            userDataGridView.DataSource = null;
            userDataGridView.DataSource = myUsers;
            userDataGridView.Refresh();
        }

        private void resetUserButton_Click(object sender, EventArgs e)
        {
            resetForm();
        }
    }
}
