namespace Qrve.Application.DTOs.ProductContainer.ProductVariants;
    public class ProductVariantsResponseDto
    {
        public string Id { get; set; } = default!;
        public string Name { get; set; } = default!;
        public decimal AdditionalPrice { get; set; } = 0;
        public DateTime CreatedDate {  get; set; }
    }
