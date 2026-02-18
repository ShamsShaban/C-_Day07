using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Problems_day07
{
    internal class Car
    {
        #region Properties
        public int Id { get; set; }
        public string Brand { get; set; }
        public decimal Price { get; set; }
        #endregion

        #region Constructors
        /*Constructor chaining was not used because the question
        didnot specify default values for the missing parameters*/
        public Car() { }
        public Car(int _id, string _brand, decimal _price)
        {
            Id = _id;
            Brand = _brand;
            Price = _price;
        }
        public Car(int _id)
        {
            Id = _id;
        }
        public Car(int _id, string _brand)
        {
            Id = _id;
            Brand = _brand;
        }
        #endregion

        #region Methods
        public override string ToString()
        {
            return $"Car [Id={Id}, Brand={Brand}, Price={Price}]";
        }
        #endregion


    }
}
