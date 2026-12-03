namespace DNSLab.Web.API.Coupon.DTOs;

public record ValidateCouponRequest(
    string Code,
    long TotalAmount);
