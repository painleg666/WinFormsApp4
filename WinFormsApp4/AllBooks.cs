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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace WinFormsApp4
{
    public partial class AllBooks : Form
    {
        public AllBooks()
        {
            InitializeComponent();
            LoadData();

            // Настройка ListView
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;

            // Добавляем колонки (ширину подбирай под свои данные)
            listView1.Columns.Add("ID", 50);
            listView1.Columns.Add("Name", 200);
            listView1.Columns.Add("Author", 200);
            listView1.Columns.Add("Year", 212);
            // Включаем пользовательскую отрисовку
            listView1.OwnerDraw = true;

            // Красим заголовки
            listView1.DrawColumnHeader += (s, e) =>
            {
                e.Graphics.FillRectangle(Brushes.Sienna, e.Bounds);
                TextRenderer.DrawText(e.Graphics, e.Header.Text, e.Font, e.Bounds,
                                      Color.White, TextFormatFlags.Left);
            };

            // Оставляем строки по умолчанию
            listView1.DrawItem += (s, e) => e.DrawDefault = true;
            listView1.DrawSubItem += (s, e) => e.DrawDefault = true;
            listView1.OwnerDraw = true;
            listView1.BackColor = Color.Beige;

        }
        private void LoadData()
        {
            string connString = "Host=localhost; Port=5432; Database=Library; Username=postgres; Password=123456";

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string sql = "SELECT * FROM public.\"Library_full\""; // замените на свою таблицу и колонку

                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        // Создаем строку для ListView
                        var item = new ListViewItem(reader["id"].ToString());
                        item.SubItems.Add(reader["name"].ToString());
                        item.SubItems.Add(reader["author"].ToString());
                        item.SubItems.Add(reader["year"].ToString());
                        listView1.Items.Add(item);
                    }
                }
            }
        }


        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Paint(object sender, PaintEventArgs e)
        {
            string text = "Список всех книг библиотеки";
            Font font = new Font("MingLiU_HKSCS-ExtB", 24, FontStyle.Bold);

            // Позиция текста (сверху слева)
            float x = 85;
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
