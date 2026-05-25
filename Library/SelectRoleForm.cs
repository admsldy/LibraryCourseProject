using System;
using System.Windows.Forms;

namespace Library
{
    public partial class SelectRoleForm : Form
    {
        public SelectRoleForm()
        {
            InitializeComponent();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            FormNavigator.Open(this, new LoginForm("Admins"));
        }

        private void btnLibrarian_Click(object sender, EventArgs e)
        {
            FormNavigator.Open(this, new LoginForm("Librarians"));
        }

        private void btnReader_Click(object sender, EventArgs e)
        {
            FormNavigator.Open(this, new ReaderForm());
        }

        private void SelectRoleForm_Load(object sender, EventArgs e)
        {

        }
    }
}