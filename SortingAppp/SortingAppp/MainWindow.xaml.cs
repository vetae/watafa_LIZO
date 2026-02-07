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
using SortingApp;

namespace SortingAppp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void QuickSort_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int[] array = ParseInput();
                var sorter = new QuickSort();
                int[] result = sorter.Sort(array);
                resultBox.Text = string.Join(", ", result);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void BubbleSort_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int[] array = ParseInput();
                var sorter = new BubbleSort();
                int[] result = sorter.Sort(array);
                resultBox.Text = string.Join(", ", result);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void InsertionSort_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int[] array = ParseInput();
                var sorter = new InsertionSort();
                int[] result = sorter.Sort(array);
                resultBox.Text = string.Join(", ", result);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private int[] ParseInput()
        {
            if (string.IsNullOrWhiteSpace(inputBox.Text))
                throw new ArgumentException("Введите числа");

            string[] values = inputBox.Text.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return values.Select(int.Parse).ToArray();
        }
    }
}