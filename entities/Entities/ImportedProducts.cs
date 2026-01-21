using System;
using System.Collections.Generic;
using System.Text;

namespace entities.Entities
{
    internal class ImportedProduct : Product
    {
        public double CustomFee { get; set; }

        public ImportedProduct()
        {

        }
        public ImportedProduct(string name, double price, double CustomFee)
            : base(name, price)
        {
            this.CustomFee = CustomFee;
        }

        public override string PriceTag()
        {
            return $"{Name} $ {(Price + CustomFee).ToString("F2")} (Custom fee: {CustomFee.ToString("F2")})";
        }
    }
}
