using BaseProjet.Models;

namespace test_1404.Forms
{
    public partial class LauotManagementForm : Form
    {
        public LauotManagementForm()
        {
            InitializeComponent();
        }

        private void managToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserManagementForm userManagementForm = new UserManagementForm();
            userManagementForm.ShowDialog();

        }

        private void managementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ProductManagementForm productManagementForm = new ProductManagementForm();
            productManagementForm.ShowDialog();

        }

        private void managementToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }
    }
}
