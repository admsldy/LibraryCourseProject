using System;
using System.Windows.Forms;

namespace Library
{
    public partial class LibrarianForm : Form
    {
        public LibrarianForm()
        {
            InitializeComponent();
        }

        private void LibrarianForm_Load(object sender, EventArgs e)
        {

        }

        private void btnManageReaders_Click(object sender, EventArgs e)
        {
            FormNavigator.Open(this, new ManageReadersForm());
        }

        private void btnIssueReturnBooks_Click(object sender, EventArgs e)
        {
            FormNavigator.Open(this, new IssueReturnBooksForm());
        }

        private void btnViewBooks_Click(object sender, EventArgs e)
        {
            FormNavigator.Open(this, new ViewBooksForm());
        }

        private void btnReaderCard_Click(object sender, EventArgs e)
        {
            FormNavigator.Open(this, new ReaderCardForm());
        }

        private void btnBookDiscard_Click(object sender, EventArgs e)
        {
            FormNavigator.Open(this, new BookDiscardForm());
        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            FormNavigator.Open(this, new StatisticsForm());
        }

        private void btnReaderRequests_Click(object sender, EventArgs e)
        {
            FormNavigator.Open(this, new ReaderRequestsForm());
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Owner?.Show();
            this.Hide();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            Application.Exit();
        }

        private void LibrarianForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}