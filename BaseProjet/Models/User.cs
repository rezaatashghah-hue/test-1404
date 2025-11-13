
using BaseProjet.Abstractions;

namespace BaseProjet.Models
{
    public class User:BaceEntiti
    {
        private string _firstname;
        private string _lastname;
        private string _phonenumber;
        private string _nationalcode;
        private string _postalcode;
        public string  BarthDate { get; set; }


        public string Email { get; set; }
        public string FirstName { get => _firstname;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentNullException("نام خود را وارد نمایید");
                }
                _firstname = value;
            }

        }
        public string LastName { get => _lastname;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentNullException("نام خانوادگی  را وارد کنید");
                }
                _lastname = value;
            }
        }
        public string PhoeNumber { 
            get => _phonenumber;
            set
            {
                if (!value.StartsWith("09") || value.Length != 11)
                {
                    throw new ArgumentException(" شماره موبایل وارد شده اشتباه است");
                }
                _phonenumber = value;
            }
        }
        public string NationalCode
        {
            get => _nationalcode;
            set
            {
                if (value.Length != 10)
                {
                    throw new ArgumentException("کد ملی صحیح نمیباشد");
                }
            }
        }
            public string PostalCode { get => _postalcode;
            set {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("کد پستی را وارد نمایید");
                }
            }
        }
    }
}
