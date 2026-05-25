using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Library
{
    partial class LibrarianForm
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LibrarianForm));
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnManageReaders = new System.Windows.Forms.Button();
            this.btnReaderRequests = new System.Windows.Forms.Button();
            this.btnIssueReturnBooks = new System.Windows.Forms.Button();
            this.btnViewBooks = new System.Windows.Forms.Button();
            this.btnreaderCard = new System.Windows.Forms.Button();
            this.btnBookDiscard = new System.Windows.Forms.Button();
            this.btnStatistics = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblTitle.Location = new System.Drawing.Point(237, 31);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(283, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Панель Бібліотекаря";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnManageReaders
            // 
            this.btnManageReaders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnManageReaders.Font = new System.Drawing.Font("Georgia", 15.75F);
            this.btnManageReaders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnManageReaders.Location = new System.Drawing.Point(270, 80);
            this.btnManageReaders.Name = "btnManageReaders";
            this.btnManageReaders.Size = new System.Drawing.Size(240, 50);
            this.btnManageReaders.TabIndex = 1;
            this.btnManageReaders.Text = "Читачі";
            this.btnManageReaders.UseVisualStyleBackColor = false;
            this.btnManageReaders.Click += new System.EventHandler(this.btnManageReaders_Click);
            // 
            // btnReaderRequests
            // 
            this.btnReaderRequests.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnReaderRequests.Font = new System.Drawing.Font("Georgia", 15.75F);
            this.btnReaderRequests.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnReaderRequests.Location = new System.Drawing.Point(270, 136);
            this.btnReaderRequests.Name = "btnReaderRequests";
            this.btnReaderRequests.Size = new System.Drawing.Size(240, 50);
            this.btnReaderRequests.TabIndex = 2;
            this.btnReaderRequests.Text = "Запити читачів";
            this.btnReaderRequests.UseVisualStyleBackColor = false;
            this.btnReaderRequests.Click += new System.EventHandler(this.btnReaderRequests_Click);
            // 
            // btnIssueReturnBooks
            // 
            this.btnIssueReturnBooks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnIssueReturnBooks.Font = new System.Drawing.Font("Georgia", 15.75F);
            this.btnIssueReturnBooks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnIssueReturnBooks.Location = new System.Drawing.Point(270, 192);
            this.btnIssueReturnBooks.Name = "btnIssueReturnBooks";
            this.btnIssueReturnBooks.Size = new System.Drawing.Size(240, 50);
            this.btnIssueReturnBooks.TabIndex = 3;
            this.btnIssueReturnBooks.Text = "Видача/Повернення";
            this.btnIssueReturnBooks.UseVisualStyleBackColor = false;
            this.btnIssueReturnBooks.Click += new System.EventHandler(this.btnIssueReturnBooks_Click);
            // 
            // btnViewBooks
            // 
            this.btnViewBooks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnViewBooks.Font = new System.Drawing.Font("Georgia", 15.75F);
            this.btnViewBooks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnViewBooks.Location = new System.Drawing.Point(270, 248);
            this.btnViewBooks.Name = "btnViewBooks";
            this.btnViewBooks.Size = new System.Drawing.Size(240, 50);
            this.btnViewBooks.TabIndex = 4;
            this.btnViewBooks.Text = "Перегляд книг";
            this.btnViewBooks.UseVisualStyleBackColor = false;
            this.btnViewBooks.Click += new System.EventHandler(this.btnViewBooks_Click);
            // 
            // btnreaderCard
            // 
            this.btnreaderCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnreaderCard.Font = new System.Drawing.Font("Georgia", 15.75F);
            this.btnreaderCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnreaderCard.Location = new System.Drawing.Point(270, 304);
            this.btnreaderCard.Name = "btnreaderCard";
            this.btnreaderCard.Size = new System.Drawing.Size(240, 50);
            this.btnreaderCard.TabIndex = 5;
            this.btnreaderCard.Text = "Картка читача";
            this.btnreaderCard.UseVisualStyleBackColor = false;
            this.btnreaderCard.Click += new System.EventHandler(this.btnReaderCard_Click);
            // 
            // btnBookDiscard
            // 
            this.btnBookDiscard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnBookDiscard.Font = new System.Drawing.Font("Georgia", 15.75F);
            this.btnBookDiscard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnBookDiscard.Location = new System.Drawing.Point(270, 360);
            this.btnBookDiscard.Name = "btnBookDiscard";
            this.btnBookDiscard.Size = new System.Drawing.Size(240, 50);
            this.btnBookDiscard.TabIndex = 6;
            this.btnBookDiscard.Text = "Списання книг";
            this.btnBookDiscard.UseVisualStyleBackColor = false;
            this.btnBookDiscard.Click += new System.EventHandler(this.btnBookDiscard_Click);
            // 
            // btnStatistics
            // 
            this.btnStatistics.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnStatistics.Font = new System.Drawing.Font("Georgia", 15.75F);
            this.btnStatistics.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnStatistics.Location = new System.Drawing.Point(270, 416);
            this.btnStatistics.Name = "btnStatistics";
            this.btnStatistics.Size = new System.Drawing.Size(240, 50);
            this.btnStatistics.TabIndex = 7;
            this.btnStatistics.Text = "Статистика";
            this.btnStatistics.UseVisualStyleBackColor = false;
            this.btnStatistics.Click += new System.EventHandler(this.btnStatistics_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnExit.Font = new System.Drawing.Font("Georgia", 12F);
            this.btnExit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnExit.Location = new System.Drawing.Point(672, 472);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(100, 35);
            this.btnExit.TabIndex = 8;
            this.btnExit.Text = "Вийти";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // LibrarianForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(232)))), ((int)(((byte)(223)))));
            this.ClientSize = new System.Drawing.Size(784, 520);
            this.Controls.Add(this.btnStatistics);
            this.Controls.Add(this.btnBookDiscard);
            this.Controls.Add(this.btnIssueReturnBooks);
            this.Controls.Add(this.btnViewBooks);
            this.Controls.Add(this.btnreaderCard);
            this.Controls.Add(this.btnReaderRequests);
            this.Controls.Add(this.btnManageReaders);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnExit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "LibrarianForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Панель Бібліотекаря";
            this.Load += new System.EventHandler(this.LibrarianForm_Load_1);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lblTitle;
        private Button btnManageReaders;
        private Button btnReaderRequests;
        private Button btnIssueReturnBooks;
        private Button btnViewBooks;
        private Button btnreaderCard;
        private Button btnBookDiscard;
        private Button btnStatistics;
        private Button btnExit;
    }
}