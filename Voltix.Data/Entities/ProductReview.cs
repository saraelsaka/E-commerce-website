namespace Voltix.Data.Entities;

/// <summary>
/// One review a customer wrote about a product. The rating is a whole number
/// from 1 to 5, and the product keeps the average in Product.RatingAvg so the
/// cards can show it without reading every review.
/// </summary>
public class ProductReview
{
    public int ProductReviewId { get; set; }
    public int ProductId { get; set; }
    public int UserId { get; set; }

    /// <summary>1 to 5 stars.</summary>
    public int Rating { get; set; }

    /// <summary>What the customer wrote. Null when they only clicked the stars.</summary>
    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Product Product { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
}
