namespace entities.Entities
{
    internal class UsedProduct : Product
    {
        public DateTime ManufactureDate { get; set; }

        public UsedProduct() { }

        public UsedProduct(string name, double price, DateTime ManufactureDate) 
            : base(name, price)
        {
            this.ManufactureDate = ManufactureDate;
        }

        public override string PriceTag()
        {
            return $"{Name} $ {Price} (Manufacture date: {ManufactureDate.ToString("dd/MM/yyyy")})";
        }
    }
}
