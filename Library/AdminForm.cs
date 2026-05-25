using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {

        }

        private void btnManageBooks_Click(object sender, EventArgs e)
        {
            FormNavigator.Open(this, new ManageBooksForm());
        }


        private void btnManageAuthors_Click(object sender, EventArgs e)
        { 
            FormNavigator.Open(this, new ManageAuthorsForm());
        }


        private void btnManagePublishers_Click(object sender, EventArgs e)
        {
            FormNavigator.Open(this, new ManagePublishersForm());
        }

        private void btnManageGenres_Click(object sender, EventArgs e)
        {
            FormNavigator.Open(this, new ManageGenresForm());
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Owner?.Show();
            this.Hide();
        }



        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }

        private void AdminForm_Load_1(object sender, EventArgs e)
        {

        }
    }

}


