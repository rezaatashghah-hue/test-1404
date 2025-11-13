
using BaseProjet.Abstractions;

namespace BaseProjet.Models
{
    public class Product:BaceEntiti
    {
        private decimal _price;
        private int _inventory;
        private string _name;
        private string _model;

        
        public decimal Price { get => _price;
        set
            {
                if (value < 700 || value > 5000)
                {
                    throw new ArgumentException(" مبلغ  نمی تواند بیشتر از پتج هزار وکمتر از هفتصد باشد ");
                }
                _price = value;
            }
        }
        public int Inventory
        {
            get => _inventory;
            set
            {
                if (value < 1 || value > 99)
                {
                    throw new ArgumentException("نعداد نباید کمتر از یک و بیشتر از 99 باشد");
                }
                _inventory = value; 
            }
        }
        public string Name { get => _name;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("نام محصول را وارد نمایید");
                }
            _name = value;
            }
                }


        public string Model { get => _model;
        set
            {
                if (string.IsNullOrEmpty(_model))
                {
                    throw new ArgumentException("مدل دستگاه را وارد نمایید");
                }
               _model = value;
            }
        }




    }
}
