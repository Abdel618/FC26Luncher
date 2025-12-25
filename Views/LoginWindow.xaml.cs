using FC26Companion.Services;
using System.Windows;
using System.Windows.Input;

namespace FC26Companion.Views
{
    public partial class LoginWindow : Window
    {
        private readonly AuthenticationService _authService;

        public LoginWindow()
        {
            InitializeComponent();
            // This path needs to be correct.
            string accountsPath = "accounts.json"; // Point to the new local file
            _authService = new AuthenticationService(accountsPath);
        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var user = _authService.Authenticate(UsernameTextBox.Text, PasswordBox.Password);

            if (user != null)
            {
                // Login successful
                var mainWindow = new MainWindow(user); // Pass the authenticated user
                mainWindow.Show();
                this.Close();
            }
            else
            {
                // Login failed
                ErrorTextBlock.Text = "Invalid username or password.";
                ErrorTextBlock.Visibility = Visibility.Visible;
            }
        }
    }
}
