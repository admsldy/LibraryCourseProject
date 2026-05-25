using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Library.ApiClients;

namespace Library
{
    public partial class BookStatusForm : Form
    {
        private readonly LibrarianApiClient librarianApiClient = new LibrarianApiClient();

        public BookStatusForm()
        {
            InitializeComponent();
        }

        private async void BookStatusForm_Load(object sender, EventArgs e)
        {
            await LoadBookListAsync();
        }

        private async System.Threading.Tasks.Task LoadBookListAsync()
        {
            try
            {
                DataTable data = await librarianApiClient.GetBooksForDiscardAsync();

                cmbBooks.DataSource = data;
                cmbBooks.DisplayMember = "BookName";
                cmbBooks.ValueMember = "IdLibraryBook";
                cmbBooks.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show( this, 
                    $"Помилка при завантаженні списку книг: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadBookStatusChartAsync(int bookId)
        {
            try
            {
                DataTable data = await librarianApiClient.GetBookStatusDataAsync(bookId);

                chartBookStatus.Series.Clear();
                var series = chartBookStatus.Series.Add("Статус");
                series.ChartType = SeriesChartType.Column;

                foreach (DataRow row in data.Rows)
                {
                    series.Points.AddXY(row["Статус"], row["Кількість"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show( this, 
                    $"Помилка при завантаженні статусів книги: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void cmbBooks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBooks.SelectedValue == null)
                return;

            if (!int.TryParse(cmbBooks.SelectedValue.ToString(), out int selectedBookId))
                return;

            await LoadBookStatusChartAsync(selectedBookId);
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
    }
}