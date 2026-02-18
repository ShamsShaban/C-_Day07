using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Problems_day07
{
    internal class Parent
    {
        #region Properties
        public int X { get; set; }
        public int Y { get; set; }
        #endregion

        #region Constructors
        public Parent(int _x, int _y)
        {
            X = _x;
            Y = _y;
        }
        #endregion

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
        public virtual int Product()
        { 
            return X * Y;
        }
    }
}
