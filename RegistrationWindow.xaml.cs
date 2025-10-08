using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace ModuleThreeApp
{
    /// <summary>
    /// Логика взаимодействия для RegistrationWindow.xaml
    /// </summary>
    public partial class RegistrationWindow : Window
    {
        public RegistrationWindow()
        {
            InitializeComponent();
        }

        private void RegistrateButton_Click(object sender, RoutedEventArgs e)
        {
            var surname = SurnameTextBox.Text;
            var name = NameTextBox.Text;
            var login = LoginTextBox.Text;
            var password = PasswordTextBox.Password;
            var role = RoleComboBox.SelectedIndex;

            if(surname.Equals("") || name.Equals("") || login.Equals("") 
                || password.Equals("") || role == -1)
            {
                MessageBox.Show("Пожалуйста, заполните все поля!");
            }
            else
            {
                AddNewUser(surname, name, login, password, role);
            }
        }

        private void AddNewUser(string surname, string name, string login, string password, int role)
        {
            var userRole = "";

            if (role == 1)
            {
                userRole = "Администратор";
            }
            else if (role == 0) {
                userRole = "Пользователь";
            }

            string query = "INSERT INTO Users(surname, name, login, password, role, isBlocked, lastEnterDate) " +
                $"VALUES('{surname}', '{name}', '{login}', '{password}', '{userRole}', 0, GETDATE())";

            var databaseConnection = new Database();

            try
            {
                SqlCommand command = new SqlCommand(query, databaseConnection.GetConnection());

                databaseConnection.OpenConnection();

                if (command.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show("Пользователь успешно создан!");
                }
                else MessageBox.Show("Не удалось сохранить нового пользователя!");
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);            
            }
            finally
            {
                databaseConnection.CloseConnection();
            }
        }
    }
}
