namespace API.Models.DTOs
{
    public class CategoryResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Type { get; set; } // 1: Income (Gelir), 2: Expense (Gider)
    }
}