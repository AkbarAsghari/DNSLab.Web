namespace DNSLab.Web.API.Coupon.DTOs;

public record CouponValidationResponse(
    Guid Id,
    long DiscountAmount);
