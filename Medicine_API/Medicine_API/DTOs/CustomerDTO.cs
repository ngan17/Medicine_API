namespace Medicine_API.DTOs
{
    public class CustomerDTO
    {
        public  int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
