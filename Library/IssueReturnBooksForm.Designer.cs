using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Library
{
    partial class IssueReturnBooksForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IssueReturnBooksForm));
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabIssueBooks = new System.Windows.Forms.TabPage();
            this.lblReaderIssue = new System.Windows.Forms.Label();
            this.cmbReaderIssue = new System.Windows.Forms.ComboBox();
            this.lblBookIssue = new System.Windows.Forms.Label();
            this.cmbBookIssue = new System.Windows.Forms.ComboBox();
            this.lblIssueDate = new System.Windows.Forms.Label();
            this.dtpIssueDate = new System.Windows.Forms.DateTimePicker();
            this.btnIssue = new System.Windows.Forms.Button();
            this.tabReturnBooks = new System.Windows.Forms.TabPage();
            this.lblReaderReturn = new System.Windows.Forms.Label();
            this.cmbReaderReturn = new System.Windows.Forms.ComboBox();
            this.lblBookReturn = new System.Windows.Forms.Label();
            this.cmbBookReturn = new System.Windows.Forms.ComboBox();
            this.lblReturnDate = new System.Windows.Forms.Label();
            this.dtpReturnDate = new System.Windows.Forms.DateTimePicker();
            this.btnReturn = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.tabControl.SuspendLayout();
            this.tabIssueBooks.SuspendLayout();
            this.tabReturnBooks.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabIssueBooks);
            this.tabControl.Controls.Add(this.tabReturnBooks);
            this.tabControl.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tabControl.Location = new System.Drawing.Point(20, 20);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(460, 320);
            this.tabControl.TabIndex = 0;
            // 
            // tabIssueBooks
            // 
            this.tabIssueBooks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(232)))), ((int)(((byte)(223)))));
            this.tabIssueBooks.Controls.Add(this.lblReaderIssue);
            this.tabIssueBooks.Controls.Add(this.cmbReaderIssue);
            this.tabIssueBooks.Controls.Add(this.lblBookIssue);
            this.tabIssueBooks.Controls.Add(this.cmbBookIssue);
            this.tabIssueBooks.Controls.Add(this.lblIssueDate);
            this.tabIssueBooks.Controls.Add(this.dtpIssueDate);
            this.tabIssueBooks.Controls.Add(this.btnIssue);
            this.tabIssueBooks.Location = new System.Drawing.Point(4, 32);
            this.tabIssueBooks.Name = "tabIssueBooks";
            this.tabIssueBooks.Size = new System.Drawing.Size(452, 284);
            this.tabIssueBooks.TabIndex = 0;
            this.tabIssueBooks.Text = "Видача книг";
            // 
            // lblReaderIssue
            // 
            this.lblReaderIssue.Font = new System.Drawing.Font("Georgia", 12F);
            this.lblReaderIssue.Location = new System.Drawing.Point(20, 20);
            this.lblReaderIssue.Name = "lblReaderIssue";
            this.lblReaderIssue.Size = new System.Drawing.Size(100, 23);
            this.lblReaderIssue.TabIndex = 0;
            this.lblReaderIssue.Text = "Ім\'я читача:";
            // 
            // cmbReaderIssue
            // 
            this.cmbReaderIssue.Font = new System.Drawing.Font("Georgia", 12F);
            this.cmbReaderIssue.Location = new System.Drawing.Point(150, 20);
            this.cmbReaderIssue.Name = "cmbReaderIssue";
            this.cmbReaderIssue.Size = new System.Drawing.Size(250, 26);
            this.cmbReaderIssue.TabIndex = 1;
            // 
            // lblBookIssue
            // 
            this.lblBookIssue.Font = new System.Drawing.Font("Georgia", 12F);
            this.lblBookIssue.Location = new System.Drawing.Point(20, 60);
            this.lblBookIssue.Name = "lblBookIssue";
            this.lblBookIssue.Size = new System.Drawing.Size(100, 23);
            this.lblBookIssue.TabIndex = 2;
            this.lblBookIssue.Text = "Назва книги:";
            // 
            // cmbBookIssue
            // 
            this.cmbBookIssue.Font = new System.Drawing.Font("Georgia", 12F);
            this.cmbBookIssue.Location = new System.Drawing.Point(150, 60);
            this.cmbBookIssue.Name = "cmbBookIssue";
            this.cmbBookIssue.Size = new System.Drawing.Size(250, 26);
            this.cmbBookIssue.TabIndex = 3;
            // 
            // lblIssueDate
            // 
            this.lblIssueDate.Font = new System.Drawing.Font("Georgia", 12F);
            this.lblIssueDate.Location = new System.Drawing.Point(20, 100);
            this.lblIssueDate.Name = "lblIssueDate";
            this.lblIssueDate.Size = new System.Drawing.Size(100, 23);
            this.lblIssueDate.TabIndex = 4;
            this.lblIssueDate.Text = "Дата видачі:";
            // 
            // dtpIssueDate
            // 
            this.dtpIssueDate.Font = new System.Drawing.Font("Georgia", 12F);
            this.dtpIssueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpIssueDate.Location = new System.Drawing.Point(150, 100);
            this.dtpIssueDate.Name = "dtpIssueDate";
            this.dtpIssueDate.Size = new System.Drawing.Size(250, 26);
            this.dtpIssueDate.TabIndex = 5;
            // 
            // btnIssue
            // 
            this.btnIssue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnIssue.Font = new System.Drawing.Font("Georgia", 12F);
            this.btnIssue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnIssue.Location = new System.Drawing.Point(150, 150);
            this.btnIssue.Name = "btnIssue";
            this.btnIssue.Size = new System.Drawing.Size(120, 40);
            this.btnIssue.TabIndex = 6;
            this.btnIssue.Text = "Видати";
            this.btnIssue.UseVisualStyleBackColor = false;
            this.btnIssue.Click += new System.EventHandler(this.btnIssue_Click);
            // 
            // tabReturnBooks
            // 
            this.tabReturnBooks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(232)))), ((int)(((byte)(223)))));
            this.tabReturnBooks.Controls.Add(this.lblReaderReturn);
            this.tabReturnBooks.Controls.Add(this.cmbReaderReturn);
            this.tabReturnBooks.Controls.Add(this.lblBookReturn);
            this.tabReturnBooks.Controls.Add(this.cmbBookReturn);
            this.tabReturnBooks.Controls.Add(this.lblReturnDate);
            this.tabReturnBooks.Controls.Add(this.dtpReturnDate);
            this.tabReturnBooks.Controls.Add(this.btnReturn);
            this.tabReturnBooks.Location = new System.Drawing.Point(4, 32);
            this.tabReturnBooks.Name = "tabReturnBooks";
            this.tabReturnBooks.Size = new System.Drawing.Size(452, 284);
            this.tabReturnBooks.TabIndex = 1;
            this.tabReturnBooks.Text = "Повернення книг";
            // 
            // lblReaderReturn
            // 
            this.lblReaderReturn.Font = new System.Drawing.Font("Georgia", 12F);
            this.lblReaderReturn.Location = new System.Drawing.Point(20, 20);
            this.lblReaderReturn.Name = "lblReaderReturn";
            this.lblReaderReturn.Size = new System.Drawing.Size(100, 23);
            this.lblReaderReturn.TabIndex = 0;
            this.lblReaderReturn.Text = "Ім\'я читача:";
            // 
            // cmbReaderReturn
            // 
            this.cmbReaderReturn.Font = new System.Drawing.Font("Georgia", 12F);
            this.cmbReaderReturn.Location = new System.Drawing.Point(156, 20);
            this.cmbReaderReturn.Name = "cmbReaderReturn";
            this.cmbReaderReturn.Size = new System.Drawing.Size(250, 26);
            this.cmbReaderReturn.TabIndex = 1;
            this.cmbReaderReturn.SelectedIndexChanged += new System.EventHandler(this.cmbReaderReturn_SelectedIndexChanged);
            // 
            // lblBookReturn
            // 
            this.lblBookReturn.Font = new System.Drawing.Font("Georgia", 12F);
            this.lblBookReturn.Location = new System.Drawing.Point(20, 60);
            this.lblBookReturn.Name = "lblBookReturn";
            this.lblBookReturn.Size = new System.Drawing.Size(100, 23);
            this.lblBookReturn.TabIndex = 2;
            this.lblBookReturn.Text = "Назва книги:";
            // 
            // cmbBookReturn
            // 
            this.cmbBookReturn.Font = new System.Drawing.Font("Georgia", 12F);
            this.cmbBookReturn.Location = new System.Drawing.Point(156, 60);
            this.cmbBookReturn.Name = "cmbBookReturn";
            this.cmbBookReturn.Size = new System.Drawing.Size(250, 26);
            this.cmbBookReturn.TabIndex = 3;
            // 
            // lblReturnDate
            // 
            this.lblReturnDate.Font = new System.Drawing.Font("Georgia", 12F);
            this.lblReturnDate.Location = new System.Drawing.Point(16, 100);
            this.lblReturnDate.Name = "lblReturnDate";
            this.lblReturnDate.Size = new System.Drawing.Size(138, 23);
            this.lblReturnDate.TabIndex = 4;
            this.lblReturnDate.Text = "Дата повернення:";
            // 
            // dtpReturnDate
            // 
            this.dtpReturnDate.Font = new System.Drawing.Font("Georgia", 12F);
            this.dtpReturnDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpReturnDate.Location = new System.Drawing.Point(156, 100);
            this.dtpReturnDate.Name = "dtpReturnDate";
            this.dtpReturnDate.Size = new System.Drawing.Size(250, 26);
            this.dtpReturnDate.TabIndex = 5;
            // 
            // btnReturn
            // 
            this.btnReturn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnReturn.Font = new System.Drawing.Font("Georgia", 12F);
            this.btnReturn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnReturn.Location = new System.Drawing.Point(150, 150);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(120, 40);
            this.btnReturn.TabIndex = 6;
            this.btnReturn.Text = "Повернути";
            this.btnReturn.UseVisualStyleBackColor = false;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnBack.Font = new System.Drawing.Font("Georgia", 12F);
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnBack.Location = new System.Drawing.Point(380, 361);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 35);
            this.btnBack.TabIndex = 1;
            this.btnBack.Text = "Назад";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // IssueReturnBooksForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(232)))), ((int)(((byte)(223)))));
            this.ClientSize = new System.Drawing.Size(500, 420);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.btnBack);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "IssueReturnBooksForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Видача та повернення";
            this.Load += new System.EventHandler(this.IssueReturnBooksForm_Load);
            this.tabControl.ResumeLayout(false);
            this.tabIssueBooks.ResumeLayout(false);
            this.tabReturnBooks.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private TabControl tabControl;
        private TabPage tabIssueBooks;
        private TabPage tabReturnBooks;
        private Label lblReaderIssue;
        private ComboBox cmbReaderIssue;
        private Label lblBookIssue;
        private ComboBox cmbBookIssue;
        private Label lblIssueDate;
        private DateTimePicker dtpIssueDate;
        private Button btnIssue;
        private Label lblReaderReturn;
        private ComboBox cmbReaderReturn;
        private Label lblBookReturn;
        private ComboBox cmbBookReturn;
        private Label lblReturnDate;
        private DateTimePicker dtpReturnDate;
        private Button btnReturn;
        private Button btnBack;
    }
}
