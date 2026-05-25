using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Library
{
    partial class BookAvailabilityForm
    {
        private IContainer components = null;

        private Label lblTitle;
        private ComboBox cmbGenres;
        private ComboBox cmbPublishers;
        private ComboBox cmbAuthors;
        private Button btnFilterByGenre;
        private Button btnFilterByPublisher;
        private Button btnFilterByAuthor;
        private Button btnBack;
        private DataGridView dgvBooks;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BookAvailabilityForm));
            this.lblTitle = new System.Windows.Forms.Label();
            this.cmbGenres = new System.Windows.Forms.ComboBox();
            this.cmbPublishers = new System.Windows.Forms.ComboBox();
            this.cmbAuthors = new System.Windows.Forms.ComboBox();
            this.btnFilterByGenre = new System.Windows.Forms.Button();
            this.btnFilterByPublisher = new System.Windows.Forms.Button();
            this.btnFilterByAuthor = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.dgvBooks = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.lblTitle.Location = new System.Drawing.Point(290, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(235, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Доступність книг";
            // 
            // cmbGenres
            // 
            this.cmbGenres.Font = new System.Drawing.Font("Georgia", 12F);
            this.cmbGenres.FormattingEnabled = true;
            this.cmbGenres.Location = new System.Drawing.Point(50, 80);
            this.cmbGenres.Name = "cmbGenres";
            this.cmbGenres.Size = new System.Drawing.Size(210, 26);
            this.cmbGenres.TabIndex = 1;
            // 
            // cmbPublishers
            // 
            this.cmbPublishers.Font = new System.Drawing.Font("Georgia", 12F);
            this.cmbPublishers.FormattingEnabled = true;
            this.cmbPublishers.Location = new System.Drawing.Point(278, 80);
            this.cmbPublishers.Name = "cmbPublishers";
            this.cmbPublishers.Size = new System.Drawing.Size(244, 26);
            this.cmbPublishers.TabIndex = 2;
            // 
            // cmbAuthors
            // 
            this.cmbAuthors.Font = new System.Drawing.Font("Georgia", 12F);
            this.cmbAuthors.FormattingEnabled = true;
            this.cmbAuthors.Location = new System.Drawing.Point(540, 80);
            this.cmbAuthors.Name = "cmbAuthors";
            this.cmbAuthors.Size = new System.Drawing.Size(210, 26);
            this.cmbAuthors.TabIndex = 3;
            // 
            // btnFilterByGenre
            // 
            this.btnFilterByGenre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnFilterByGenre.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnFilterByGenre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnFilterByGenre.Location = new System.Drawing.Point(50, 120);
            this.btnFilterByGenre.Name = "btnFilterByGenre";
            this.btnFilterByGenre.Size = new System.Drawing.Size(210, 35);
            this.btnFilterByGenre.TabIndex = 4;
            this.btnFilterByGenre.Text = "Фільтрувати за жанром";
            this.btnFilterByGenre.UseVisualStyleBackColor = false;
            this.btnFilterByGenre.Click += new System.EventHandler(this.btnFilterByGenre_Click);
            // 
            // btnFilterByPublisher
            // 
            this.btnFilterByPublisher.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnFilterByPublisher.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnFilterByPublisher.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnFilterByPublisher.Location = new System.Drawing.Point(278, 120);
            this.btnFilterByPublisher.Name = "btnFilterByPublisher";
            this.btnFilterByPublisher.Size = new System.Drawing.Size(244, 35);
            this.btnFilterByPublisher.TabIndex = 5;
            this.btnFilterByPublisher.Text = "Фільтрувати за видавництвом";
            this.btnFilterByPublisher.UseVisualStyleBackColor = false;
            this.btnFilterByPublisher.Click += new System.EventHandler(this.btnFilterByPublisher_Click);
            // 
            // btnFilterByAuthor
            // 
            this.btnFilterByAuthor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnFilterByAuthor.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnFilterByAuthor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnFilterByAuthor.Location = new System.Drawing.Point(540, 120);
            this.btnFilterByAuthor.Name = "btnFilterByAuthor";
            this.btnFilterByAuthor.Size = new System.Drawing.Size(210, 35);
            this.btnFilterByAuthor.TabIndex = 6;
            this.btnFilterByAuthor.Text = "Фільтрувати за автором";
            this.btnFilterByAuthor.UseVisualStyleBackColor = false;
            this.btnFilterByAuthor.Click += new System.EventHandler(this.btnFilterByAuthor_Click);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnBack.Font = new System.Drawing.Font("Georgia", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnBack.Location = new System.Drawing.Point(680, 420);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(90, 35);
            this.btnBack.TabIndex = 7;
            this.btnBack.Text = "Назад";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // dgvBooks
            // 
            this.dgvBooks.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Georgia", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBooks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Georgia", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBooks.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvBooks.Location = new System.Drawing.Point(50, 170);
            this.dgvBooks.Name = "dgvBooks";
            this.dgvBooks.Size = new System.Drawing.Size(700, 230);
            this.dgvBooks.TabIndex = 8;
            // 
            // BookAvailabilityForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(232)))), ((int)(((byte)(223)))));
            this.ClientSize = new System.Drawing.Size(800, 470);
            this.Controls.Add(this.dgvBooks);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnFilterByAuthor);
            this.Controls.Add(this.btnFilterByPublisher);
            this.Controls.Add(this.btnFilterByGenre);
            this.Controls.Add(this.cmbAuthors);
            this.Controls.Add(this.cmbPublishers);
            this.Controls.Add(this.cmbGenres);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "BookAvailabilityForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Фільтрація книг";
            this.Load += new System.EventHandler(this.BookAvailabilityForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
