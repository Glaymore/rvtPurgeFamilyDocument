using System.Windows;
using System.Windows.Input;

namespace rvtPurgeFamilyDocument.Views.Windows
{
    public partial class MainWindow : Window
    {
        public MainWindow(string title)
        {
            InitializeComponent();
            TitleText.Text = title.ToUpper();
        }


        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }
    }
}
