using menedzerBudzetu.Models;
using menedzerBudzetu.Services;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace BudgetApp
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Transaction> Transactions = new();

        public MainWindow()
        {
            InitializeComponent();

            // Wczytaj dane
            foreach (var item in DataService.Load())
                Transactions.Add(item);

            TransactionGrid.ItemsSource = Transactions;
            DateInput.SelectedDate = DateTime.Now;

            TransactionGrid.LoadingRow += TransactionGrid_LoadingRow;

            UpdateSummary();
        }

        private void AddTransaction_Click(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(AmountInput.Text, out decimal amount))
            {
                MessageBox.Show("Nieprawidłowa kwota");
                return;
            }

            var categoryItem = CategoryInput.SelectedItem as ComboBoxItem;

            Transactions.Add(new Transaction
            {
                Date = DateInput.SelectedDate ?? DateTime.Now,
                Name = NameInput.Text,
                Amount = amount,
                Category = categoryItem?.Content?.ToString() ?? "Inne"
            });

            DataService.Save(Transactions.ToList());
            UpdateSummary();

            NameInput.Text = "";
            AmountInput.Text = "";
        }

        private void TransactionGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            if (e.Row.Item is Transaction transaction)
            {
                e.Row.Foreground = transaction.Amount > 0 ? Brushes.Green : Brushes.Red;
            }
        }


        private void UpdateSummary()
        {
            decimal income = Transactions.Where(t => t.Amount > 0).Sum(t => t.Amount);
            decimal expenses = Transactions.Where(t => t.Amount < 0).Sum(t => t.Amount);
            decimal balance = income + expenses;

            IncomeText.Text = $"Suma przychodów: {income:C}";
            ExpenseText.Text = $"Suma wydatków: {expenses:C}";
            BalanceText.Text = $"Saldo: {balance:C}";
        }
    }
}
