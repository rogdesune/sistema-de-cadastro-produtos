namespace entities.Entities
{
    internal class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public Product ()
        {

        }
        public Product (string Name, double Price)
        {
            this.Name = Name;
            this.Price = Price;
        }

        public virtual string PriceTag()
        {
            return $"{Name} $ {Price}";
        }
    }
}
