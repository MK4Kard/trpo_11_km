using System;
using System.Collections.Generic;
using System.IO;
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
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Globalization;

namespace trpo_11.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private readonly string path = "Products";
        private int _numOfValidErrors;
        public bool Valid => _numOfValidErrors == 0;
        private string type = "";
        private Product _product = new();
        public Product Product
        {
            get => _product;
            set
            {
                _product = value;
                OnPropertyChanged();
            }
        }
        public Product? SelectedProduct { get; set; }
        
        public MainPage()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            var file = $"{path}/{_product.Name}.{type.ToLower()}";

            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            switch (type.ToLower())
            {
                case "csv":
                    var csv = new StreamWriter(file);
                    csv.WriteLine("Name,Count,Price");
                    csv.WriteLine($"{_product.Name},{_product.Count},{_product.Price}");
                    break;
                case "json":
                    var json = JsonSerializer.Serialize<Product>(_product, options);
                    File.WriteAllText(file, json);
                    break;
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {

        }

        private void CreateDoc_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox? comboBox = sender as ComboBox;
            if (comboBox == null) return;

            type = (comboBox.SelectedItem as ComboBoxItem).Content.ToString();
        }

        private void TextBox_Error(object sender, ValidationErrorEventArgs e)
        {
            if (e.Action == ValidationErrorEventAction.Added)
                _numOfValidErrors++;
            else
                _numOfValidErrors--;

            OnPropertyChanged(nameof(Valid));
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
