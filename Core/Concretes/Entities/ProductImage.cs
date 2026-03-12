namespace Core.Concretes.Entities
{
    public class ProductImage
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public virtual Product Product { get; set; }
        public string Url { get; set; }
        public string Caption { get; set; }
    }
}
