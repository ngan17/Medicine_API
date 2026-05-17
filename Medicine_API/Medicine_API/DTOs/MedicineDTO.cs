namespace Medicine_API.DTOs
{
    public class MedicineDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public int CategoryId { get; set; }

        public string? Unit { get; set; }

        public string? Description { get; set; }

        public bool? IsPrescriptionRequired { get; set; }

        public bool? IsActive { get; set; }

        public DateTime? CreatedAt { get; set; }

    }
}
