using Microsoft.EntityFrameworkCore;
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
using System.Windows.Shapes;
using WpfApp1_312_EF.ModelsCool;

namespace WpfApp1_312_EF
{
    /// <summary>
    /// Логика взаимодействия для AddProductWindowAlt.xaml
    /// </summary>
    public partial class AddProductWindowAlt : Window
    {
        BikeStoresContext context = new BikeStoresContext();
        public Product Product { get; set; }

        public AddProductWindowAlt(BikeStoresContext context)
        {
            InitializeComponent();
            this.context = context;

            context.Categories.Load();
            context.Brands.Load();

            cbCategory.ItemsSource = context.Categories.Local.ToBindingList();
            cbCategory.SelectedIndex = 0;

            cbBrand.ItemsSource = context.Brands.Local.ToBindingList();
            cbBrand.SelectedIndex = 0;
        }

        public AddProductWindowAlt(BikeStoresContext context, Product product)
        {
            InitializeComponent();
            this.context = context;
            this.Product = product;

            context.Categories.Load();
            context.Brands.Load();

            cbCategory.ItemsSource = context.Categories.Local.ToBindingList();
            cbCategory.SelectedValue = Product.Category;

            cbBrand.ItemsSource = context.Brands.Local.ToBindingList();
            cbBrand.SelectedValue = Product.Brand;

            tbProductName.Text = Product.ProductName;
            tbListPrice.Text = Product.ListPrice.ToString();
            tbModelYear.Text = Product.ModelYear.ToString();
        }

        private void ButtonCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void ButtonOk_Click(object sender, RoutedEventArgs e)
        {
            if (Product == null)
            {
                Product = new Product();
            }

            Product.ProductName = tbProductName.Text;
            Product.ListPrice = decimal.Parse(tbListPrice.Text);
            Product.ModelYear = short.Parse(tbModelYear.Text);
            Product.CategoryId = (cbCategory.SelectedItem as Category).Id;
            Product.BrandId = (cbBrand.SelectedItem as Brand).Id;

            DialogResult = true;
            Close();
        }
    }
}
