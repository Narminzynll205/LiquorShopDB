namespace WebApplication2.Models
{
    public class Product : BaseEntity
    {
        
        public int Id { get; set; }
        public string Title { get; set; }
        public string Desc { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
    
}
}
