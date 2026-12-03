using DNSLab.Web.API.Common.Result;
using DNSLab.Web.API.Coupon.DTOs;

namespace DNSLab.Web.API.Coupon;

public interface ICouponApiClient
{
    Task<Result<CouponValidationResponse>> ValidateAsync(
        ValidateCouponRequest request,
        CancellationToken cancellationToken = default);
}
