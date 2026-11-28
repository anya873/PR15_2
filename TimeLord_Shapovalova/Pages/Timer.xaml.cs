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
using System.Windows.Threading;

namespace TimeLord_Shapovalova.Pages
{
    /// <summary>
    /// Логика взаимодействия для Timer.xaml
    /// </summary>
    public partial class Timer : Page
    {
        public DispatcherTimer dispatcherTimer = new DispatcherTimer();
        public float full_second = 0;
        public bool start_timer = false;
        public Timer()
        {
            InitializeComponent();
            dispatcherTimer.Tick += TimerSecond;
            dispatcherTimer.Interval = new TimeSpan(0, 0, 1);
        }
        private void TimerSecond(object sender, EventArgs e)
        {
            if (full_second > 0)
            {
                full_second--;
                float hours = (int)(full_second / 60 / 60);
                float minutes = (int)(full_second / 60) - (hours * 60);
                float seconds = full_second - (hours * 60 * 60) - (minutes * 60);
                string s_seconds = seconds.ToString();
                if (seconds < 10) s_seconds = "0" + seconds;
                string s_minutes = minutes.ToString();
                if (minutes < 10) s_minutes = "0" + minutes;
                string s_hours = hours.ToString();
                if (hours < 10) s_hours = "0" + hours;
                time.Content = s_hours + ":" + s_seconds + ":" + s_seconds;
            }
            else
            {
                dispatcherTimer.Stop();
                start_timer = false;
                start.Content = "Начать";
                MessageBox.Show("Время вышло");
            }

        }

        private void StartTimer(object sender, RoutedEventArgs e)
        {
            if(start_timer== false)
            {
                if(float.TryParse(seconds.Text, out float time))
                {
                    full_second = time;
                }
                else
                {
                    MessageBox.Show("Введите секунды");
                    return;
                }
                dispatcherTimer.Start();
                start_timer = true;
                start.Content = "Стоп";
            }
            else
            {
                dispatcherTimer.Stop();
                start_timer = false;
                start.Content = "Продолжить";
            }
        }
    }
}
