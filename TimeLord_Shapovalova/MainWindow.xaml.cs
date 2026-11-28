using System;
using System.Collections.Generic;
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

namespace TimeLord_Shapovalova
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            OpenPages(pages.Stopwatch);
        }
        public enum pages
        {
            Stopwatch,
            Timer
        }
        public void OpenPages(pages _page)
        {
            if(_page == pages.Stopwatch) frame.Navigate(new Pages.Stopwatch());
            if (_page == pages.Timer) frame.Navigate(new Pages.Timer());
        }

        private void sled_str(object sender, RoutedEventArgs e)
        {
            OpenPages(pages.Timer);
        }
    }
}
