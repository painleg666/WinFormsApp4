namespace WinFormsApp4
{
    partial class Menu
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            pictureBox1 = new PictureBox();
            button1 = new Button();
            button2 = new Button();
            button4 = new Button();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox5 = new PictureBox();
            button3 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1218, 571);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(203, 129, 70);
            button1.FlatAppearance.BorderColor = Color.BurlyWood;
            button1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("MingLiU_HKSCS-ExtB", 20.25F, FontStyle.Bold);
            button1.ForeColor = Color.WhiteSmoke;
            button1.Location = new Point(462, 37);
            button1.Name = "button1";
            button1.Size = new Size(317, 87);
            button1.TabIndex = 2;
            button1.Text = "Просмотреть все книги";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(203, 129, 70);
            button2.FlatAppearance.BorderColor = Color.BurlyWood;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("MingLiU_HKSCS-ExtB", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.WhiteSmoke;
            button2.Location = new Point(462, 187);
            button2.Name = "button2";
            button2.Size = new Size(319, 87);
            button2.TabIndex = 3;
            button2.Text = "Поиск книги";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(203, 129, 70);
            button4.FlatAppearance.BorderColor = Color.BurlyWood;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("MingLiU_HKSCS-ExtB", 20.25F, FontStyle.Bold);
            button4.ForeColor = Color.WhiteSmoke;
            button4.Location = new Point(462, 351);
            button4.Name = "button4";
            button4.Size = new Size(319, 87);
            button4.TabIndex = 5;
            button4.Text = "Добавить/Удалить книгу";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(210, 175, 117);
            pictureBox2.Image = Properties.Resources._384f1202702e2bee0e359c5085b312d5;
            pictureBox2.Location = new Point(413, 66);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(412, 165);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.FromArgb(210, 175, 117);
            pictureBox3.Image = Properties.Resources._384f1202702e2bee0e359c5085b312d5;
            pictureBox3.Location = new Point(413, 208);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(412, 193);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 7;
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.FromArgb(210, 175, 117);
            pictureBox5.Image = Properties.Resources._384f1202702e2bee0e359c5085b312d5;
            pictureBox5.Location = new Point(413, 364);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(412, 193);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 9;
            pictureBox5.TabStop = false;
            // 
            // button3
            // 
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Gabriola", 10F);
            button3.Location = new Point(823, 524);
            button3.Name = "button3";
            button3.Size = new Size(110, 33);
            button3.TabIndex = 10;
            button3.Text = "Library by pain";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click_1;
            // 
            // Menu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Tan;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(1219, 569);
            Controls.Add(button3);
            Controls.Add(button4);
            Controls.Add(pictureBox5);
            Controls.Add(button2);
            Controls.Add(pictureBox3);
            Controls.Add(button1);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            DoubleBuffered = true;
            ForeColor = SystemColors.ButtonHighlight;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Menu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Button button1;
        private Button button2;
        private Button button4;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox5;
        private Button button3;
    }
}
