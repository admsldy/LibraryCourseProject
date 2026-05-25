using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Library.ApiClients;
using Library.Dtos;
using System.Text.RegularExpressions;

namespace Library
{
    public partial class CreateBookRequestForm : Form
    {
        private readonly List<BookRequestBookDto> selectedBooks;
        private readonly ReaderApiClient readerApiClient = new ReaderApiClient();

        public CreateBookRequestForm(List<BookRequestBookDto> selectedBooks)
        {
            InitializeComponent();

            this.selectedBooks = selectedBooks;
            ShowSelectedBooks();
        }

        private void ShowSelectedBooks()
        {
            string bookNames = string.Join(
                Environment.NewLine,
                selectedBooks.Select(book => "- " + book.BookName));

            lblBooks.Text = bookNames;
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string readerName = txtReaderName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();

            if (string.IsNullOrWhiteSpace(readerName))
            {
                MessageBox.Show(this, "Будь ласка, введіть ПІБ.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Regex.IsMatch(readerName, @"^[a-zA-Zа-яА-ЯіІїЇєЄґҐ\s]+$"))
            {
                MessageBox.Show(this, "ПІБ може містити тільки літери та пробіли.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show(this, "Будь ласка, введіть телефон.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Regex.IsMatch(phone, @"^\d{9}$"))
            {
                MessageBox.Show(this, "Будь ласка, введіть 9 цифр номера після +380.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show(this, "Будь ласка, введіть адресу.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CreateBookRequestDto request = new CreateBookRequestDto
            {
                ReaderName = readerName,
                Phone = phone,
                Address = address,
                Books = selectedBooks
            };

            try
            {
                await readerApiClient.CreateBookRequestAsync(request);

                MessageBox.Show(this,
                    "Заявку успішно надіслано бібліотекарю.",
                    "Успіх",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, 
                    $"Помилка при надсиланні заявки: {ex.Message}",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CreateBookRequestForm_Load(object sender, EventArgs e)
        {

        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}