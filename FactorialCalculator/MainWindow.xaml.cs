using System.Diagnostics;
using System.Numerics;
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

namespace FactorialCalculator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //finished, tested
        public MainWindow()
        {
            InitializeComponent();
        }

        //finished, tested
        public static BigInteger Factorial(uint n)
        {
            if (n == 0) return 1;
            BigInteger factorial = 1;
            for (uint i = 1; i <= n; i++)
            {
                factorial *= i;
            }
            return factorial;
        }

        //finished, tested
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            NumberTextBox.Focus();
        }

        //finished, tested
        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            uint number = 0;
            bool succeded = uint.TryParse(NumberTextBox.Text, out number);
            if (!succeded)
            {
                MessageBox.Show("Invalid number.", "Calculate factorial", MessageBoxButton.OK, MessageBoxImage.Warning);
                NumberTextBox.Focus();
                NumberTextBox.SelectAll();
                return;
            }
            Stopwatch stopwatch = Stopwatch.StartNew();
            BigInteger factorial = Factorial(number);
            stopwatch.Stop();
            string factorialString = factorial.ToString();
            FactorialTextBox.Text = factorialString;
            DigitsLabel.Content = factorialString.Length.ToString();
            TimeElapsedLabel.Content = stopwatch.Elapsed.ToString();
        }
    }
}