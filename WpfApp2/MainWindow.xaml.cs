using System;
using System.Collections.Generic;
using System.Windows;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        public List<SaleItem> Cart { get; set; } = new List<SaleItem>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItem.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                string.IsNullOrWhiteSpace(txtQty.Text))
            {
                MessageBox.Show("Please fill all fields.", "Warning",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Invalid price!", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(txtQty.Text, out int qty))
            {
                MessageBox.Show("Invalid quantity!", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var item = new SaleItem
            {
                ItemName = txtItem.Text,
                Price = price,
                Quantity = qty,
                Total = price * qty
            };

            Cart.Add(item);

            dgCart.ItemsSource = null;
            dgCart.ItemsSource = Cart;

            UpdateGrandTotal();

            txtItem.Clear();
            txtPrice.Clear();
            txtQty.Clear();
        }

        private void UpdateGrandTotal()
        {
            decimal total = 0;
            foreach (var item in Cart)
            {
                total += item.Total;
            }

            txtGrandTotal.Text = total.ToString("0.00");
        }

        private void PrintReceipt_Click(object sender, RoutedEventArgs e)
        {
            if (Cart.Count == 0)
            {
                MessageBox.Show("Cart is empty!", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string receipt = "********** RECEIPT **********\n\n";

            foreach (var item in Cart)
            {
                receipt += $"{item.ItemName}  x{item.Quantity}  =  {item.Total:0.00}\n";
            }

            receipt += "\n----------------------------\n";
            receipt += $"Grand Total: {txtGrandTotal.Text}\n";
            receipt += "******************************";

            MessageBox.Show(receipt, "Receipt",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    
    public class SaleItem
    {
        public string ItemName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Total { get; set; }
    }
}
