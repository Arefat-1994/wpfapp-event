using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Collections.ObjectModel;

namespace SimplePOS
{
    public partial class ReceiptWindow : Window
    {
        public ReceiptWindow(ObservableCollection<SaleItem> items, string grandTotal)
        {
            InitializeComponent();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("----- SALES RECEIPT -----");
            sb.AppendLine();

            foreach (var i in items)
            {
                sb.AppendLine($"{i.ItemName}  x{i.Quantity}   {i.Total:0.00}");
            }

            sb.AppendLine("--------------------------");
            sb.AppendLine($"Grand Total: {grandTotal}");
            sb.AppendLine("--------------------------");
            sb.AppendLine("Thank You!");

            txtReceipt.Text = sb.ToString();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
