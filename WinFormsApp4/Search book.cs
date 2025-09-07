using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;
using System.Xml.Linq;

namespace WinFormsApp4
{
    public partial class Search_book : Form
    {
        private string connString = "Host=localhost;Port=5432;Database=Library;Username=postgres;Password=123456";

        public Search_book()
        {
            InitializeComponent();
            this.Text = "Search Book"; // Заголовок окна
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                if (string.IsNullOrWhiteSpace(txtName.Text) &&
                string.IsNullOrWhiteSpace(txtAuthor.Text) &&
                string.IsNullOrWhiteSpace(txtYear.Text))
                {
                    MessageBox.Show("Введите хотя бы одно значение для поиска.", "Поиск",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string sql = "SELECT id, name, author, year FROM public.\"Library_full\" WHERE 1=1";

                if (!string.IsNullOrWhiteSpace(txtName.Text))
                    sql += " AND name ILIKE @name";

                if (!string.IsNullOrWhiteSpace(txtAuthor.Text))
                    sql += " AND author ILIKE @author";

                if (!string.IsNullOrWhiteSpace(txtYear.Text))
                    sql += " AND year = @year";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    if (!string.IsNullOrWhiteSpace(txtName.Text))
                        cmd.Parameters.AddWithValue("name", "%" + txtName.Text + "%");

                    if (!string.IsNullOrWhiteSpace(txtAuthor.Text))
                        cmd.Parameters.AddWithValue("author", "%" + txtAuthor.Text + "%");

                    if (!string.IsNullOrWhiteSpace(txtYear.Text) && int.TryParse(txtYear.Text, out int year))
                        cmd.Parameters.AddWithValue("year", year);

                    DataTable dt = new DataTable();
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
                    da.Fill(dt);

                    dgvBooks.DataSource = dt;
                    // Настройка колонок после поиска
                    foreach (DataGridViewColumn col in dgvBooks.Columns)
                    {
                        col.Resizable = DataGridViewTriState.True;
                        col.SortMode = DataGridViewColumnSortMode.NotSortable;
                    }

                    dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    if (dgvBooks.Columns["id"] != null) dgvBooks.Columns["id"].FillWeight = 10;
                    if (dgvBooks.Columns["name"] != null) dgvBooks.Columns["name"].FillWeight = 10;
                    if (dgvBooks.Columns["author"] != null) dgvBooks.Columns["author"].FillWeight = 10;
                    if (dgvBooks.Columns["year"] != null) dgvBooks.Columns["year"].FillWeight = 10;

                    if (dt.Rows.Count == 0)
                        MessageBox.Show("Книг по заданным параметрам не найдено.", "Ошибка!",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (dt.Rows.Count > 0)
                        MessageBox.Show("Книги по заданным параметрам найдены(а).", "Успешно!",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
            }
        }

        private void pictureBox4_Paint(object sender, PaintEventArgs e)
        {
            string text = "Поиск книги по названию, автору или году";
            Font font = new Font("MingLiU_HKSCS-ExtB", 19, FontStyle.Bold);

            // Позиция текста (сверху слева)
            float x = 10;
            float y = 15;

            // Рисуем обводку
            Brush outlineBrush = Brushes.Black;
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx != 0 || dy != 0)
                        e.Graphics.DrawString(text, font, outlineBrush, x + dx, y + dy);
                }
            }

            // Рисуем основной текст поверх
            Brush textBrush = Brushes.WhiteSmoke;
            e.Graphics.DrawString(text, font, textBrush, x, y);
        }
    }
}

