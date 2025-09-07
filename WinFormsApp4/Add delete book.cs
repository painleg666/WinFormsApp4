using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace WinFormsApp4
{
    public partial class Add_delete_book : Form
    {
        private NpgsqlConnection connection;
        private NpgsqlDataAdapter dataAdapter;
        private DataTable dataTable;
        private NpgsqlCommandBuilder commandBuilder;

        public Add_delete_book()
        {
            InitializeComponent();
            LoadData();
            dataGridView1.Columns["name"].Width = 200;
            dataGridView1.Columns["author"].Width = 200;
            dataGridView1.Columns["year"].Width = 168;
            MyMessageBox.Show("Для добавления книги, вводите данные в столбцы.");

        }

        private void LoadData()
        {
            string connString = "Host=localhost; Port=5432; Database=Library; Username=postgres; Password=123456";
            connection = new NpgsqlConnection(connString);
            // Колонка id только для чтения
            try
            {
                connection.Open();

                string sql = "SELECT id, name, author, year FROM public.\"Library_full\" ORDER BY id";
                dataAdapter = new NpgsqlDataAdapter(sql, connection);

                // Генерация команд INSERT, UPDATE, DELETE
                commandBuilder = new NpgsqlCommandBuilder(dataAdapter);

                dataTable = new DataTable();
                dataAdapter.Fill(dataTable);

                // Устанавливаем первичный ключ
                if (dataTable.PrimaryKey.Length == 0)
                {
                    DataColumn[] keyColumns = new DataColumn[1];
                    keyColumns[0] = dataTable.Columns["id"];
                    dataTable.PrimaryKey = keyColumns;
                }

                dataGridView1.DataSource = dataTable;
                dataGridView1.AllowUserToAddRows = true;
                dataGridView1.AllowUserToDeleteRows = true;

                // Делаем id только для чтения
                if (dataGridView1.Columns["id"] != null)
                    dataGridView1.Columns["id"].ReadOnly = true;

            }
            catch (Exception ex)
            {            
                MessageBox.Show("Ошибка подключения к базе: ", "Ошибка!" + ex.Message,
                            MessageBoxButtons.OK, MessageBoxIcon.Information );
            }
        }


        // Кнопка "Сохранить изменения"
        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                dataAdapter.Update(dataTable);
                MessageBox.Show("Изменения сохранены в базе данных!", "Успешно!",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {         
                MessageBox.Show("Ошибка сохранения: ", "Ошибка!" + ex.Message,
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }



        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string connString = "Host=localhost;Port=5432;Database=Library;Username=postgres;Password=123456";

            string nameToDelete = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(nameToDelete))
            {              
                MessageBox.Show("Введите имя для удаления в строке справа.", "Внимание!",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    // Обычный точный поиск по названию
                    string query = @"DELETE FROM public.""Library_full"" WHERE ""name"" = @name";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        // Передаём параметр как текст
                        cmd.Parameters.Add("name", NpgsqlTypes.NpgsqlDbType.Text).Value = nameToDelete;
                        // Альтернативно: cmd.Parameters.AddWithValue("name", nameToDelete);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {                         
                            MessageBox.Show($"Элемент с именем '{nameToDelete}' успешно удалён!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();  // Обновляем данные после удаления
                        }
                        else 
                        {
                            MessageBox.Show("Элемент с таким названием не найден.", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении", "Ошибка" + ex.Message,
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void pictureBox4_Paint(object sender, PaintEventArgs e)
        {
            string text = "Список доступных книг библиотеки";
            Font font = new Font("Arial", 24, FontStyle.Bold);

            // Позиция текста (сверху слева)
            float x = 15;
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
