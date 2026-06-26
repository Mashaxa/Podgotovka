using System.Windows;
using System.Windows.Controls;
using Podgotovka.Helpers;

namespace Podgotovka.Pages
{
    public partial class TeacherPage : Page
    {
        private Frame _mainFrame;

        public TeacherPage(Frame frame)
        {
            _mainFrame = frame;
            InitializeComponent();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            UserSession.CurrentUser = null;
            _mainFrame.Navigate(new LoginPage(_mainFrame));
        }
    }
}