using System;
using System.Windows;
using BikeDrive.WPF.Models;
using BikeDrive.WPF.Services;

namespace BikeDrive.WPF.Views
{
    public partial class ProductFormWindow : Window
    {
        private readonly Product _product;
        private readonly bool _isNew;

        public ProductFormWindow(Product product)
        {
            InitializeComponent();
            _isNew = product == null;
            _product = product ?? new Product();
            Title = _isNew ? "Добавление товара" : "Редактирование товара";

            CbCategory.ItemsSource = ProductService.LoadRef("category");
            CbManufacturer.ItemsSource = ProductService.LoadRef("manufacturer");
            CbSupplier.ItemsSource = ProductService.LoadRef("supplier");
            CbUnit.ItemsSource = ProductService.LoadRef("unit");

            TbArticle.Text = _product.Article;
            TbName.Text = _product.Name;
            TbPrice.Text = _product.Price == 0 ? "" : _product.Price.ToString();
            TbDiscount.Text = _product.Discount.ToString();
            TbStock.Text = _product.StockQty.ToString();
            TbDesc.Text = _product.Description;
            TbPhoto.Text = _product.Photo;
            CbCategory.SelectedValue = _product.CategoryId;
            CbManufacturer.SelectedValue = _product.ManufacturerId;
            CbSupplier.SelectedValue = _product.SupplierId;
            CbUnit.SelectedValue = _product.UnitId;
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbArticle.Text) || string.IsNullOrWhiteSpace(TbName.Text))
            {
                MessageBox.Show("Артикул и наименование обязательны.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!decimal.TryParse(TbPrice.Text, out var price) || price < 0)
            {
                MessageBox.Show("Цена должна быть неотрицательным числом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!int.TryParse(TbDiscount.Text, out var discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Скидка должна быть от 0 до 100.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!int.TryParse(TbStock.Text, out var stock) || stock < 0)
            {
                MessageBox.Show("Количество должно быть положительным.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (CbCategory.SelectedItem == null || CbManufacturer.SelectedItem == null || CbSupplier.SelectedItem == null || CbUnit.SelectedItem == null)
            {
                MessageBox.Show("Выберите значения во всех справочниках.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _product.Article = TbArticle.Text.Trim();
            _product.Name = TbName.Text.Trim();
            _product.Price = price;
            _product.Discount = discount;
            _product.StockQty = stock;
            _product.Description = TbDesc.Text.Trim();
            _product.Photo = string.IsNullOrWhiteSpace(TbPhoto.Text) ? null : TbPhoto.Text.Trim();
            _product.CategoryId = ((RefItem)CbCategory.SelectedItem).Id;
            _product.ManufacturerId = ((RefItem)CbManufacturer.SelectedItem).Id;
            _product.SupplierId = ((RefItem)CbSupplier.SelectedItem).Id;
            _product.UnitId = ((RefItem)CbUnit.SelectedItem).Id;

            try
            {
                ProductService.Save(_product);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить.\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnCancel(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}