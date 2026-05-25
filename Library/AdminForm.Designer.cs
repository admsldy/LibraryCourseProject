using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Library
{
    partial class AdminForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminForm));
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnManageBooks = new System.Windows.Forms.Button();
            this.btnManageAuthors = new System.Windows.Forms.Button();
            this.btnManagePublishers = new System.Windows.Forms.Button();
            this.btnManageGenres = new System.Windows.Forms.Button();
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
            this.lblTitle.Size = new System.Drawing.Size(315, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Панель Адміністратора";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnManageBooks
            // 
            this.btnManageBooks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnManageBooks.Font = new System.Drawing.Font("Georgia", 15.75F);
            this.btnManageBooks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnManageBooks.Location = new System.Drawing.Point(290, 80);
            this.btnManageBooks.Name = "btnManageBooks";
            this.btnManageBooks.Size = new System.Drawing.Size(200, 50);
            this.btnManageBooks.TabIndex = 1;
            this.btnManageBooks.Text = "Книги";
            this.btnManageBooks.UseVisualStyleBackColor = false;
            this.btnManageBooks.Click += new System.EventHandler(this.btnManageBooks_Click);
            // 
            // btnManageAuthors
            // 
            this.btnManageAuthors.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnManageAuthors.Font = new System.Drawing.Font("Georgia", 15.75F);
            this.btnManageAuthors.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnManageAuthors.Location = new System.Drawing.Point(290, 165);
            this.btnManageAuthors.Name = "btnManageAuthors";
            this.btnManageAuthors.Size = new System.Drawing.Size(200, 50);
            this.btnManageAuthors.TabIndex = 3;
            this.btnManageAuthors.Text = "Автори";
            this.btnManageAuthors.UseVisualStyleBackColor = false;
            this.btnManageAuthors.Click += new System.EventHandler(this.btnManageAuthors_Click);
            // 
            // btnManagePublishers
            // 
            this.btnManagePublishers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnManagePublishers.Font = new System.Drawing.Font("Georgia", 15.75F);
            this.btnManagePublishers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnManagePublishers.Location = new System.Drawing.Point(290, 250);
            this.btnManagePublishers.Name = "btnManagePublishers";
            this.btnManagePublishers.Size = new System.Drawing.Size(200, 50);
            this.btnManagePublishers.TabIndex = 4;
            this.btnManagePublishers.Text = "Видавництва";
            this.btnManagePublishers.UseVisualStyleBackColor = false;
            this.btnManagePublishers.Click += new System.EventHandler(this.btnManagePublishers_Click);
            // 
            // btnManageGenres
            // 
            this.btnManageGenres.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnManageGenres.Font = new System.Drawing.Font("Georgia", 15.75F);
            this.btnManageGenres.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnManageGenres.Location = new System.Drawing.Point(290, 335);
            this.btnManageGenres.Name = "btnManageGenres";
            this.btnManageGenres.Size = new System.Drawing.Size(200, 50);
            this.btnManageGenres.TabIndex = 5;
            this.btnManageGenres.Text = "Жанри";
            this.btnManageGenres.UseVisualStyleBackColor = false;
            this.btnManageGenres.Click += new System.EventHandler(this.btnManageGenres_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(5)))), ((int)(((byte)(5)))));
            this.btnExit.Font = new System.Drawing.Font("Georgia", 12F);
            this.btnExit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(185)))), ((int)(((byte)(182)))));
            this.btnExit.Location = new System.Drawing.Point(672, 414);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(100, 35);
            this.btnExit.TabIndex = 7;
            this.btnExit.Text = "Вийти";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(232)))), ((int)(((byte)(223)))));
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.btnManageGenres);
            this.Controls.Add(this.btnManagePublishers);
            this.Controls.Add(this.btnManageAuthors);
            this.Controls.Add(this.btnManageBooks);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnExit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Панель Адміністратора";
            this.Load += new System.EventHandler(this.AdminForm_Load_1);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lblTitle;
        private Button btnManageBooks;
        private Button btnManageAuthors;
        private Button btnManagePublishers;
        private Button btnManageGenres;
        private Button btnExit;
    }
}
