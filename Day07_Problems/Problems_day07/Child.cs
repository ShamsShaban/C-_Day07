using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems_day07
{
    internal class Child : Parent
    {
        #region Properties
        public int Z { get; set; }
        #endregion

        #region Constructors
        public Child(int _x, int _y, int _z) : base(_x, _y)
        {
            Z = _z;
        }
        #endregion

        #region Methods
        public override string ToString()
        {
            return $"({X}, {Y}, {Z})";
        }
        //public new int Product()
        //{
        //    return X * Y * Z;
        //}
        public override int Product()
        {
            return X * Y * Z;
        }

        #endregion
    }
}
