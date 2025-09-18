namespace CafeAPI.DTOs.MenuDTOS
{
    public class MenuDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsPopular { get; set; }
        public string? ImageUrl { get; set; }
    }
}
