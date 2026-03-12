namespace Core.Concretes.Entities
{
    public class ProductAttribute
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public virtual Product Product { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
