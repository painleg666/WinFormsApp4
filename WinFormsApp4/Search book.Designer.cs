namespace WinFormsApp4
{
    partial class Search_book
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Search_book));
            pictureBox1 = new PictureBox();
            txtName = new TextBox();
            txtAuthor = new TextBox();
            txtYear = new TextBox();
            button1 = new Button();
            dgvBooks = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._1679288022_happyhouse_guru_p_neoetika_zolotaya_polka_polki_instagram_23;
            pictureBox1.Location = new Point(1, -1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1147, 554);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // txtName
            // 
            txtName.Location = new Point(306, 99);
            txtName.Multiline = true;
            txtName.Name = "txtName";
            txtName.Size = new Size(142, 35);
            txtName.TabIndex = 2;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(473, 99);
            txtAuthor.Multiline = true;
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(142, 35);
            txtAuthor.TabIndex = 3;
            // 
            // txtYear
            // 
            txtYear.Location = new Point(636, 99);
            txtYear.Multiline = true;
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(142, 35);
            txtYear.TabIndex = 4;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(203, 129, 70);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Historic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.WhiteSmoke;
            button1.Location = new Point(795, 99);
            button1.Name = "button1";
            button1.Size = new Size(68, 35);
            button1.TabIndex = 5;
            button1.Text = "Поиск книги";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // dgvBooks
            // 
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooks.Location = new Point(269, 199);
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.Size = new Size(610, 354);
            dgvBooks.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(210, 175, 117);
            label1.Font = new Font("Sitka Small", 18F);
            label1.ForeColor = Color.WhiteSmoke;
            label1.Location = new Point(309, 61);
            label1.Name = "label1";
            label1.Size = new Size(139, 35);
            label1.TabIndex = 7;
            label1.Text = "Название";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(210, 175, 117);
            label2.Font = new Font("Sitka Small", 18F);
            label2.ForeColor = Color.WhiteSmoke;
            label2.Location = new Point(493, 62);
            label2.Name = "label2";
            label2.Size = new Size(90, 35);
            label2.TabIndex = 8;
            label2.Text = "Автор";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(210, 175, 117);
            label3.Font = new Font("Sitka Small", 18F);
            label3.ForeColor = Color.WhiteSmoke;
            label3.Location = new Point(674, 62);
            label3.Name = "label3";
            label3.Size = new Size(59, 35);
            label3.TabIndex = 9;
            label3.Text = "Год";
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(269, -1);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(611, 60);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 11;
            pictureBox4.TabStop = false;
            pictureBox4.Paint += pictureBox4_Paint;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.FromArgb(210, 175, 117);
            pictureBox3.Image = Properties.Resources._384f1202702e2bee0e359c5085b312d5;
            pictureBox3.Location = new Point(269, 61);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(376, 193);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 12;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(210, 175, 117);
            pictureBox2.Image = Properties.Resources._384f1202702e2bee0e359c5085b312d5;
            pictureBox2.Location = new Point(621, 61);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(259, 193);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 13;
            pictureBox2.TabStop = false;
            // 
            // Search_book
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1141, 549);
            Controls.Add(button1);
            Controls.Add(dgvBooks);
            Controls.Add(label3);
            Controls.Add(txtYear);
            Controls.Add(pictureBox2);
            Controls.Add(label2);
            Controls.Add(txtAuthor);
            Controls.Add(label1);
            Controls.Add(txtName);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox4);
            Controls.Add(pictureBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Search_book";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library search by author";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private TextBox txtName;
        private TextBox txtAuthor;
        private TextBox txtYear;
        private Button button1;
        private DataGridView dgvBooks;
        private Label label1;
        private Label label2;
        private Label label3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
    }
}