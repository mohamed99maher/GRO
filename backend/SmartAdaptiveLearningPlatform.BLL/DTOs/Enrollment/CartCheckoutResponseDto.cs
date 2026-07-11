namespace SmartAdaptiveLearningPlatform.BLL
{
    public class CartCheckoutResponseDto
    {
        public int CoursesCount { get; set; }
        public decimal TotalAmount { get; set; }
        public string TransactionId { get; set; } = string.Empty;
        public string PaymentUrl { get; set; } = string.Empty;
    }
}
