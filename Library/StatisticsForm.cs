using System;
using System.Windows.Forms;

namespace Library
{
    public partial class StatisticsForm : Form
    {
        public StatisticsForm()
        {
            InitializeComponent();
        }

        private void btnTopReaders_Click(object sender, EventArgs e)
        {
            TopReadersForm topReadersForm = new TopReadersForm();
            topReadersForm.Show();
            topReadersForm.Owner = this;
            this.Hide();

        }

        private void btnBookStatus_Click(object sender, EventArgs e)
        {
            BookStatusForm bookStatusForm = new BookStatusForm();
            bookStatusForm.Show();
            bookStatusForm.Owner = this;
            this.Hide();
        }

        private void btnBooksTakenStatistics_Click(object sender, EventArgs e)
        {
            BooksTakenStatisticsForm booksTakenStatisticsForm = new BooksTakenStatisticsForm();
            booksTakenStatisticsForm.Show();
            booksTakenStatisticsForm.Owner = this;
            this.Hide();
        }

        private void btnAuthorStatistics_Click(object sender, EventArgs e)
        {
            AuthorStatisticsForm authorStatisticsForm = new AuthorStatisticsForm();
            authorStatisticsForm.Show();
            authorStatisticsForm.Owner = this;
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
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

        private void StatisticsForm_Load(object sender, EventArgs e)
        {

        }
    }
}

