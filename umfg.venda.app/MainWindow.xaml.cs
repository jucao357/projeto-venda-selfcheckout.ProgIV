using MaterialDesignThemes.Wpf;
using System.Windows;
using umfg.venda.app.ViewModels;

namespace umfg.venda.app
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();
        }
    }
}