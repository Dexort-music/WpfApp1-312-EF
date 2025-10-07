using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
using WpfApp1_312_EF.ModelsCool;

namespace WpfApp1_312_EF;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// CRUD - Create, Read, Update, Delete
/// </summary>
public partial class MainWindow : Window
{
    BikeStoresContext context = new BikeStoresContext();

    public BindingList<Product> Products { get; set; }

    public MainWindow()
    {
        InitializeComponent();

        context.Products.Load();
        context.Brands.Load();
        context.Categories.Load();

        Products = context.Products.Local.ToBindingList();

        dataGrid.ItemsSource = Products;
    }

    // создать кнопку, по нажатию на которую открывается окно с полями для создания велосипеда и кнопками "создать" и "отмена"
    // в случае, если поля заполнены нормально, из окна по нажатию "создать" возвращать новый объект Product и добавлять его в бд

    private void ButtonAdd_Click(object sender, RoutedEventArgs e)
    {
        AddProductWindow addProductWindow = new AddProductWindow(context);
        addProductWindow.ShowDialog();
    }
    
    private void ButtonAddAlt_Click(object sender, RoutedEventArgs e)
    {
        AddProductWindowAlt addProductWindow = new AddProductWindowAlt(context);
        if (addProductWindow.ShowDialog() == true)
        {
            context.Products.Add(addProductWindow.Product);
            context.SaveChanges();
        }
    }

    private void ButtonEdit_Click(object sender, RoutedEventArgs e)
    {
        if (dataGrid.SelectedIndex == -1)
        {
            return;
        }

        Product product = dataGrid.SelectedItem as Product;

        AddProductWindowAlt editProductWindow = new AddProductWindowAlt(context, product);
        if (editProductWindow.ShowDialog() == true)
        {
            context.SaveChanges();
        }
    }

    private void ButtonDelete_Click(object sender, RoutedEventArgs e)
    {
        if (dataGrid.SelectedIndex == -1)
        {
            return;
        }

        Product product = dataGrid.SelectedItem as Product;

        List<Product> productsToDelete = dataGrid.SelectedItems.Cast<Product>().ToList();

        string message = "Вы действительно хотите удалить ";
        message += productsToDelete.Count > 1 
            ? $"велосипеды ({productsToDelete.Count})?" 
            : $"велосипед {productsToDelete[0].ProductName}?";

        if (MessageBox.Show(message, "Удаление", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
        {
            context.Products.RemoveRange(productsToDelete);
            context.SaveChanges();
        }
    }
    private void FilterByName()
    {
        if (!string.IsNullOrEmpty(tbSearch.Text))
        {
            IQueryable<Product> query = context.Products.Where(p => p.ProductName.Contains(tbSearch.Text));
            dataGrid.ItemsSource = query.ToList();
        }
        else
        {
            dataGrid.ItemsSource = Products;
        }
    }

    private void ButtonSearch_Click(object sender, RoutedEventArgs e)
    {
        FilterByName();
    }

    private void Search_TextChanged(object sender, TextChangedEventArgs e)
    {
        FilterByName();
    }
}
// Microsoft.EntityFrameworkCore.SqlServer -o Models