using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _06_2025_inf04
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void sliderValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            byte r = Convert.ToByte(slider1.Value.ToString());
            byte g = Convert.ToByte(slider2.Value.ToString());
            byte b = Convert.ToByte(slider3.Value.ToString());

            rect.Fill = new SolidColorBrush(Color.FromRgb(r, g, b));
        }
    }
}