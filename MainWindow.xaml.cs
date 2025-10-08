using ModuleThreeApp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ModuleThreeApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int counter = 0;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void EnterButtonClick(object sender, RoutedEventArgs e)
        {
            counter++;
            
            if(counter <= 3)
            {
                var login = LoginTextBox.Text;
                var password = PasswordTextBox.Password;

                if (login.Equals("") || password.Equals(""))
                {
                    MessageBox.Show("Не все поля заполнены!");
                }
                else
                {
                    CheckUserExistance(login, password);
                }
            }
            else
            {
                LoginTextBox.IsEnabled = false;
                PasswordTextBox.IsEnabled = false;

                MessageBox.Show("Вы заблокированы!");
            }
            
        }

        private void CheckUserExistance(string login, string password)
        {
            SqlDataAdapter adapter = new SqlDataAdapter();
            DataTable table = new DataTable();

            string query = $"SELECT password, role, isBlocked, lastEnterDate FROM Users WHERE login = '{login}'";

            try
            {
                SqlCommand command = new SqlCommand(query, new Database().GetConnection());

                adapter.SelectCommand = command;
                adapter.Fill(table);

                if (table.Rows.Count == 1)
                {
                    if (table.Rows[0].Field<bool>("isBlocked") == false)
                    {
                        CheckPassword(password, table.Rows[0].Field<string>("password"), table.Rows[0].Field<string>("role"));
                    }
                    else MessageBox.Show("Ваша учётная запись заблокирована!");
                }
                else MessageBox.Show("Пользователь с таким логином не найден.");
            }
            catch (Exception ex) { 
                MessageBox.Show(ex.Message);
            }
        }

        private void CheckPassword(string userPassword, string password, string role)
        {
            if (userPassword.Equals(password))
            {
                MessageBox.Show("Авторизация прошла успешно!");

                switch (role)
                {
                    case "Администратор":
                        Window adminWindow = new AdministratorWindow();
                        adminWindow.Show();
                        this.Close();
                        break;
                    case "Пользователь":
                        Window userWindow = new UserWindow();
                        userWindow.Show();
                        this.Close();
                        break;
                }
            }
            else
            {
                if(counter == 3)
                {
                    BlockUser(LoginTextBox.Text);
                    MessageBox.Show("Вы заблокированы! Пожалуйста, обратитесь к администратору!");
                }
                else
                {
                    MessageBox.Show("Неправильный пароль!");
                }
            }
        }

        private void BlockUser(string login)
        {
            string query = $"UPDATE Users SET isBlocked = 1 WHERE login = '{login}'";

            try
            {
                using (var connection = new Database().GetConnection())
                {
                    SqlCommand sqlCommand = new SqlCommand(query, connection);
                    connection.Open();

                    int rowsAffected = sqlCommand.ExecuteNonQuery();

                    MessageBox.Show($"Изменён статус {rowsAffected} учётной записи!");
                    connection.Close();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}


