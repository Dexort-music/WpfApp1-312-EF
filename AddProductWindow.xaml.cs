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
    /// Логика взаимодействия для AddProductWindow.xaml
    /// </summary>
    public partial class AddProductWindow : Window
    {
        BikeStoresContext context = new BikeStoresContext();
        public AddProductWindow(BikeStoresContext context)
        {
            InitializeComponent();
            this.context = context;
        }

        private void ButtonCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void ButtonOk_Click(object sender, RoutedEventArgs e)
        {
            Product product = new Product()
            {
                ProductName = tbProductName.Text,
                ListPrice = decimal.Parse(tbListPrice.Text),
                ModelYear = short.Parse(tbModelYear.Text),
                CategoryId = int.Parse(tbCategoryId.Text),
                BrandId = int.Parse(tbBrandId.Text)
            };

            context.Products.Add(product);
            context.SaveChanges();

            DialogResult = true;
            Close();
        }
    }
}
