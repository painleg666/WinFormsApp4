using System.Windows.Forms;
using Npgsql;
using static System.Windows.Forms.DataFormats;

namespace WinFormsApp4
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Создаем и показываем форму AllBooks
            AllBooks allBooksForm = new AllBooks();
            allBooksForm.Show(); // Можно заменить на ShowDialog() для модальной формы
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Создаем и показываем форму Add_delete_book
            Add_delete_book add_delete_bookForm = new Add_delete_book();
            add_delete_bookForm.Show(); // Можно заменить на ShowDialog() для модальной формы
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Search_book searchForm = new Search_book();
            searchForm.ShowDialog();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            string connString = "Host=localhost;Port=5432;Database=Library;Username=postgres;Password=123456";

            // Предупреждение перед удалением
            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите полностью очистить таблицу?",
                "Очистка таблицы",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    string sql = @"TRUNCATE TABLE public.""Library_full"" RESTART IDENTITY;";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Таблица успешно очищена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при очистке таблицы: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
