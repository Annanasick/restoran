using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;

namespace restoran
{
    public partial class Form1 : Form
    {
        // 1. Объект для подключения к БД
        private SqlConnection connection;

        // 2. DataSet - наш "кэш" или "хранилище" данных в памяти программы
        private DataSet restaurantDataSet;

        // 3. Адаптеры для работы с каждой таблицей
        private SqlDataAdapter dishesAdapter;     // для таблицы Блюда
        private SqlDataAdapter ordersAdapter;     // для таблицы Заказы
        private SqlDataAdapter orderDetailsAdapter; // для таблицы СоставЗаказа

        // 4. Автогенераторы команд для INSERT, UPDATE, DELETE
        private SqlCommandBuilder dishesCommandBuilder;
        private SqlCommandBuilder ordersCommandBuilder;
        private SqlCommandBuilder orderDetailsCommandBuilder;

        // 5. Источники данных для привязки к DataGridView
        private BindingSource dishesBindingSource;
        private BindingSource ordersBindingSource;
        private BindingSource orderDetailsBindingSource;

        public Form1()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Заказы_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tabPageStoredProc_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 1. Получаем строку подключения из App.config
            string connectionString = ConfigurationManager.ConnectionStrings["restoran"].ConnectionString;

            // 2. Создаем объект подключения
            connection = new SqlConnection(connectionString);

            // 3. Инициализируем DataSet - наше "хранилище данных" в памяти
            restaurantDataSet = new DataSet();

            // 4. Создаем адаптеры для каждой таблицы
            dishesAdapter = new SqlDataAdapter("SELECT * FROM Блюда", connection);
            ordersAdapter = new SqlDataAdapter("SELECT * FROM Заказы", connection);
            orderDetailsAdapter = new SqlDataAdapter("SELECT * FROM СоставЗаказа", connection);

            // 5. Создаем CommandBuilder для автоматической генерации SQL-команд
            dishesCommandBuilder = new SqlCommandBuilder(dishesAdapter);
            ordersCommandBuilder = new SqlCommandBuilder(ordersAdapter);
            orderDetailsCommandBuilder = new SqlCommandBuilder(orderDetailsAdapter);

            // 6. Заполняем DataSet данными из БД
            try
            {
                connection.Open(); // Открываем подключение

                // Загружаем данные из БД в наш "кэш" (DataSet)
                dishesAdapter.Fill(restaurantDataSet, "Блюда");
                ordersAdapter.Fill(restaurantDataSet, "Заказы");
                orderDetailsAdapter.Fill(restaurantDataSet, "СоставЗаказа");

                connection.Close(); // Закрываем подключение
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
                return;
            }

            // 7. Создаем связи между таблицами в DataSet
            // Связь между Заказы и СоставЗаказа
            DataRelation relationOrderDetails = new DataRelation("OrderDetailsRelation",
                restaurantDataSet.Tables["Заказы"].Columns["НомерЗаказа"],
                restaurantDataSet.Tables["СоставЗаказа"].Columns["НомерЗаказа"]);
            restaurantDataSet.Relations.Add(relationOrderDetails);

            // Связь между Блюда и СоставЗаказа
            DataRelation relationDishDetails = new DataRelation("DishDetailsRelation",
                restaurantDataSet.Tables["Блюда"].Columns["КодБлюда"],
                restaurantDataSet.Tables["СоставЗаказа"].Columns["КодБлюда"]);
            restaurantDataSet.Relations.Add(relationDishDetails);

            // 8. Создаем и настраиваем BindingSource
            dishesBindingSource = new BindingSource();
            ordersBindingSource = new BindingSource();
            orderDetailsBindingSource = new BindingSource();

            // Настраиваем привязку данных
            dishesBindingSource.DataSource = restaurantDataSet;
            dishesBindingSource.DataMember = "Блюда";

            ordersBindingSource.DataSource = restaurantDataSet;
            ordersBindingSource.DataMember = "Заказы";

            orderDetailsBindingSource.DataSource = ordersBindingSource;
            orderDetailsBindingSource.DataMember = "OrderDetailsRelation";

            // 9. Привязываем BindingSource к DataGridView (ИСПРАВЛЕНО!)
            dataGridViewDishes.DataSource = dishesBindingSource;
            dataGridViewOrders.DataSource = ordersBindingSource; // Было dataGridViewDishes.DataSource = ordersBindingSource;
            dataGridViewOrderDetails.DataSource = orderDetailsBindingSource;

            // 10. Настраиваем видимость столбцов с ID (делаем их невидимыми)
            dataGridViewDishes.Columns["КодБлюда"].Visible = false;
            dataGridViewOrders.Columns["НомерЗаказа"].Visible = false;
            dataGridViewOrders.Columns["КодКлиента"].Visible = false;
            dataGridViewOrderDetails.Columns["КодПозиции"].Visible = false;
            dataGridViewOrderDetails.Columns["НомерЗаказа"].Visible = false;
            dataGridViewOrderDetails.Columns["КодБлюда"].Visible = false;
        }

        private void buttonSaveDishes_Click(object sender, EventArgs e)
        {
            try
            {
                connection.Open();

                // Сохраняем изменения из DataSet обратно в БД
                dishesAdapter.Update(restaurantDataSet, "Блюда");
                ordersAdapter.Update(restaurantDataSet, "Заказы");
                orderDetailsAdapter.Update(restaurantDataSet, "СоставЗаказа");

                MessageBox.Show("Изменения успешно сохранены!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        // ОДИН ЕДИНСТВЕННЫЙ метод buttonDeleteDish_Click (второй был удален)
        private void buttonDeleteDish_Click(object sender, EventArgs e)
        {
            // Удаляем выделенную строку
            if (dataGridViewDishes.CurrentRow != null)
            {
                dataGridViewDishes.Rows.RemoveAt(dataGridViewDishes.CurrentRow.Index);
            }
        }

        // Метод для кнопки "Добавить" (если нужно)
        private void buttonAddDish_Click(object sender, EventArgs e)
        {
            // Добавляем новую пустую строку в таблицу Блюда
            DataRow newRow = restaurantDataSet.Tables["Блюда"].NewRow();
            restaurantDataSet.Tables["Блюда"].Rows.Add(newRow);
        }
    }
}