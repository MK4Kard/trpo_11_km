using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.DirectoryServices.ActiveDirectory;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace trpo_11.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private readonly string path = "";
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
        public ObservableCollection<Product> Products { get; set; } = new();
        public double TotalAmount => Products.Sum(p => p.Price * p.Count);
        private string _headRep = "";
        public string HeadRep
        {
            get => _headRep;
            set
            {
                _headRep = value;
                OnPropertyChanged();
            }
        }
        private bool _isHeader = false;
        public bool IsHeader
        {
            get => _isHeader;
            set
            {
                _isHeader = value;
                OnPropertyChanged();
            }
        }
        private bool _isAmount = false;
        public bool IsAmount
        {
            get => _isAmount;
            set
            {
                _isAmount = value;
                OnPropertyChanged();
            }
        }
        
        public MainPage()
        {
            InitializeComponent();
            Products.CollectionChanged += (sender, e) => OnPropertyChanged(nameof(TotalAmount));

            var dir = App.GetProjectDirectory();
            if (dir != null)
            {
                path = Path.Combine(dir, "Products");
            }
            LoadFiles();
        }

        private void LoadFiles()
        {
            var files = Directory.GetFiles(path);
            foreach (var file in files)
            {
                var ext = Path.GetExtension(file);

                switch (ext.ToLower())
                {
                    case ".csv":
                        CsvProduct csv = new();
                        IProduct loadCsv = new CsvToProduct(csv);
                        Products.Add(loadCsv.Load(file));
                        break;
                    case ".json":
                        JsonProduct json = new();
                        IProduct loadJson = new JsonToProduct(json);
                        Products.Add(loadJson.Load(file));
                        break;
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (path == string.Empty)
            {
                MessageBox.Show("Папка не найдена");
                return;
            }

            var id = GetId(path);
            Product.Id = id;

            var file = Path.Combine(path, $"{id}_{_product.Name}.{type.ToLower()}");

            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            switch (type.ToLower())
            {
                case "csv":
                    using (StreamWriter writer = new StreamWriter(file, false))
                    {
                        writer.WriteLine("Id;Name;Count;Price");
                        writer.WriteLine($"{id};{_product.Name};{_product.Count};{_product.Price}");
                    }
                    break;
                case "json":
                    var json = JsonSerializer.Serialize<Product>(_product, options);
                    File.WriteAllText(file, json);
                    break;
            }

            _product.Path = file;
            Products.Add(_product);
            Product = new();
        }

        private int GetId(string namePath)
        {
            var files = Directory.GetFiles(namePath);
            if (files.Length == 0)
                return 1;

            var newId = 0;

            foreach (var file in files)
            {
                var fileName = Path.GetFileNameWithoutExtension(file);
                var idText = fileName.Split('_')[0];

                if (int.TryParse(idText, out int id) && id > newId)
                {
                    newId = id;
                }
            }

            return newId + 1;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedProduct == null)
            {
                MessageBox.Show("Выберите объект");
                return;
            }

            var result = MessageBox.Show("Вы точно хотите удалить объект", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                if (File.Exists(SelectedProduct.Path))
                {
                    File.Delete(SelectedProduct.Path);
                }

                Products.Remove(SelectedProduct);
                Product = new();
            }
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedProduct == null)
            {
                MessageBox.Show("Выберите объект");
                return;
            }

            var result = MessageBox.Show("Сохранить изменения", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                if (File.Exists(SelectedProduct.Path))
                {
                    var options = new JsonSerializerOptions
                    {
                        WriteIndented = true
                    };

                    var file = SelectedProduct.Path;
                    var format = Path.GetExtension(file);

                    var newName = Path.Combine(path, $"{_product.Id}_{_product.Name}{format}");
                    if (file != newName)
                    {
                        File.Move(file, newName);
                        SelectedProduct.Path = newName;
                    }

                    switch (format.ToLower())
                    {
                        case ".csv":
                            using (StreamWriter writer = new StreamWriter(newName, false))
                            {
                                writer.WriteLine("Id;Name;Count;Price");
                                writer.WriteLine($"{_product.Id};{_product.Name};{_product.Count};{_product.Price}");
                            }
                            break;
                        case ".json":
                            var json = JsonSerializer.Serialize<Product>(_product, options);
                            File.WriteAllText(newName, json);
                            break;
                    }
                }

                int index = Products.IndexOf(SelectedProduct);
                if (index != -1)
                {
                    _product.Path = SelectedProduct.Path;
                    Products[index] = _product;
                }

                Product = new();
                SelectedProduct = null;
            }
        }

        private void CreateDoc_Click(object sender, RoutedEventArgs e)
        {
            var text = "";
            var pathName = "";
            var dir = App.GetProjectDirectory();
            if (dir != null)
            {
                pathName = Path.Combine(dir, "Reports");
            }

            ITableReport report = new Report(Products);

            if (IsHeader)
            {
                report = new Header(report, _headRep);
            }

            if (IsAmount)
            {
                report = new TotalAmount(report, Products);
            }

            text = report.Generate();

            var id = GetId(pathName);
            var newPath = Path.Combine(pathName, $"{id}_Отчет.txt");
            File.WriteAllText(newPath, text);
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

        private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SelectedProduct != null)
            {
                Product = new Product
                {
                    Id = SelectedProduct.Id,
                    Name = SelectedProduct.Name,
                    Count = SelectedProduct.Count,
                    Price = SelectedProduct.Price,
                    Path = SelectedProduct.Path,
                };
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
