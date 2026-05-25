using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Library.ApiClients;

namespace Library
{
    public partial class BooksTakenStatisticsForm : Form
    {
        private readonly LibrarianApiClient librarianApiClient = new LibrarianApiClient();

        public BooksTakenStatisticsForm()
        {
            InitializeComponent();
        }

        private async void BooksTakenStatisticsForm_Load(object sender, EventArgs e)
        {
            await LoadBooksAsync();
        }

        private async System.Threading.Tasks.Task LoadBooksAsync()
        {
            try
            {
                DataTable booksTable = await librarianApiClient.GetBooksForDiscardAsync();

                checkedListBoxBooks.DataSource = booksTable;
                checkedListBoxBooks.DisplayMember = "BookName";
                checkedListBoxBooks.ValueMember = "IdLibraryBook";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Помилка при завантаженні книг: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnShowStatistics_Click(object sender, EventArgs e)
        {
            var selectedBooks = checkedListBoxBooks.CheckedItems.Cast<DataRowView>().ToList();

            if (selectedBooks.Count == 0)
            {
                MessageBox.Show(this, "Будь ласка, оберіть хоча б одну книгу.", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<int> bookIds = new List<int>();
            List<string> bookNames = new List<string>();

            foreach (var book in selectedBooks)
            {
                bookIds.Add(Convert.ToInt32(book["IdLibraryBook"]));
                bookNames.Add(book["BookName"].ToString());
            }

            try
            {
                DataTable statisticsTable = await librarianApiClient.GetBooksTakenStatisticsAsync(bookIds, bookNames);
                DisplayChart(statisticsTable);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    $"Помилка при завантаженні статистики: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DisplayChart(DataTable statisticsTable)
        {
            chartBookUsage.Series.Clear();
            chartBookUsage.ChartAreas.Clear();

            var chartArea = new ChartArea("ChartArea1");
            chartBookUsage.ChartAreas.Add(chartArea);

            var series = new Series("Кількість взяттів");
            series.ChartType = SeriesChartType.Column;

            foreach (DataRow row in statisticsTable.Rows)
            {
                series.Points.AddXY(row["Назва книги"], row["Кількість взяттів"]);
            }

            chartBookUsage.Series.Add(series);

            chartBookUsage.Titles.Clear();
            chartBookUsage.Titles.Add("Кількість взяттів вибраних книг");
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