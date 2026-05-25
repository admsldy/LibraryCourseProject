using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Library.ApiClients;

namespace Library
{
    public partial class AuthorStatisticsForm : Form
    {
        private readonly LibrarianApiClient librarianApiClient = new LibrarianApiClient();

        public AuthorStatisticsForm()
        {
            InitializeComponent();
        }

        private async void AuthorStatisticsForm_Load(object sender, EventArgs e)
        {
            await LoadAuthorsAsync();
        }

        private async System.Threading.Tasks.Task LoadAuthorsAsync()
        {
            try
            {
                DataTable authorsTable = await librarianApiClient.GetAuthorsForStatisticsAsync();

                checkedListBoxAuthors.DataSource = authorsTable;
                checkedListBoxAuthors.DisplayMember = "AuthorName";
            }
            catch (Exception ex)
            {
                MessageBox.Show( this,
                    $"Помилка при завантаженні авторів: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async void btnShowStatistics_Click(object sender, EventArgs e)
        {
            var selectedAuthors = checkedListBoxAuthors.CheckedItems.Cast<DataRowView>().ToList();

            if (selectedAuthors.Count == 0)
            {
                MessageBox.Show( this, "Будь ласка, оберіть хоча б одного автора.", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<string> authorNames = new List<string>();

            foreach (var author in selectedAuthors)
            {
                authorNames.Add(author["AuthorName"].ToString());
            }

            try
            {
                DataTable statisticsTable = await librarianApiClient.GetAuthorStatisticsAsync(authorNames);
                DisplayChart(statisticsTable);
            }
            catch (Exception ex)
            {
                MessageBox.Show( this, 
                    $"Помилка при завантаженні статистики: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DisplayChart(DataTable statisticsTable)
        {
            chartAuthorStatistics.Series.Clear();
            chartAuthorStatistics.ChartAreas.Clear();

            var chartArea = new ChartArea("ChartArea1");
            chartAuthorStatistics.ChartAreas.Add(chartArea);

            var series = new Series("Кількість книг");
            series.ChartType = SeriesChartType.Column;

            foreach (DataRow row in statisticsTable.Rows)
            {
                series.Points.AddXY(row["Автор"], row["Кількість книг"]);
            }

            chartAuthorStatistics.Series.Add(series);

            chartAuthorStatistics.Titles.Clear();
            chartAuthorStatistics.Titles.Add("Кількість книг авторів");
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