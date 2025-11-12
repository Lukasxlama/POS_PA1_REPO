using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WPF_Einkaufslistengenerator
{
    public class ShoppinglistProduct : INotifyPropertyChanged
    {
        private string _productName;
        private int _productAmount;

        public string ProductName
        {
            get => _productName;
            set
            {
                if (_productName != value)
                {
                    _productName = value;
                    OnPropertyChanged();
                }
            }
        }

        public int ProductAmount
        {
            get => _productAmount;
            set
            {
                if (_productAmount != value)
                {
                    _productAmount = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ShoppinglistProduct()
        {

        }

        public ShoppinglistProduct(string productName, int productAmount)
        {
            _productName = productName;
            _productAmount = productAmount;
        }
    }
}
