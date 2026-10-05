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

namespace Egzamin2024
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

        private void TextBox_GiveFeedback(object sender, GiveFeedbackEventArgs e)
        {
            
        }

        private void przycisk_Click(object sender, RoutedEventArgs e)
        {
            string imie = Imie.Text;
            string nazwisko = Nazwisko.Text;
            string kolor = "";

            if (niebieskie.IsChecked == true) kolor = "niebieskie";
            if (piwne.IsChecked == true) kolor = "piwne";
            if (zielone.IsChecked == true) kolor = "zielone";

            if (imie == "" || nazwisko == "")
            {
                MessageBox.Show("wprowadz dane");
            }
            else { 
                MessageBox.Show(imie + " " +  nazwisko + " kolor oczu " + kolor);
            }
        }

        private void Numer_LostFocus(object sender, RoutedEventArgs e)
        {
            int numer = Convert.ToInt32(Numer.Text);

            ZdjecieOsoba.Source = new BitmapImage(new Uri(@"\zdjecia\osoba" + numer + ".png", UriKind.Relative));
            ZdjecieFinger.Source = new BitmapImage(new Uri(@"\zdjecia\finger" + numer + ".png", UriKind.Relative));
        }
    }
}