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
using System.Windows.Shapes;

namespace ModuleThreeApp
{
    /// <summary>
    /// Логика взаимодействия для AdministratorWindow.xaml
    /// </summary>
    public partial class AdministratorWindow : Window
    {
        public AdministratorWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            string query = "SELECT * FROM Users";

            Database database = new Database();
            SqlDataAdapter adapter = new SqlDataAdapter(query, database.GetConnection());

            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);

            UsersDataGrid.ItemsSource = dataTable.DefaultView;
        }

        private void AddUserButtonClick(object sender, RoutedEventArgs e)
        {
            Window registrationWindow = new RegistrationWindow();
            registrationWindow.Show();
        }
    }
}
