namespace OnlineShops.ViewModel
{
    public class GetByCategory
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
        public string Color { get; set; }
        public string Size { get; set; }
        public string Category { get; set; }
        public List<string> PhotoUrl { get; set; }
    }
}
