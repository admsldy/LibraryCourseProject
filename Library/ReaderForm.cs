using System;
using System.Windows.Forms;

namespace Library
{
    public partial class ReaderForm : Form
    {
        public ReaderForm()
        {
            InitializeComponent();
        }

        private void ReaderForm_Load(object sender, EventArgs e)
        {

        }

        private void btnCatalog_Click(object sender, EventArgs e)
        {
            FormNavigator.Open(this, new CatalogForm());
        }

        private void btnBookAvailability_Click(object sender, EventArgs e)
        {
            FormNavigator.Open(this, new BookAvailabilityForm());
        }

        private void btnBookPopularity_Click(object sender, EventArgs e)
        {
            FormNavigator.Open(this, new BookPopularityForm());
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

        private void ReaderForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
