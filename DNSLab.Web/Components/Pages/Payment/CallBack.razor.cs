using DNSLab.Web.API.Billing;
using DNSLab.Web.API.Billing.DTOs;
using DNSLab.Web.API.Billing.Enums;
using DNSLab.Web.Enums;
using Microsoft.AspNetCore.Components;

namespace DNSLab.Web.Components.Pages.Payment;

partial class CallBack
{
    [Inject] IPaymentApiClient PaymentApiClient { get; set; }

    [Parameter]
    [SupplyParameterFromQuery]
    public long? TrackId { get; set; }

    [Parameter]
    [SupplyParameterFromQuery]
    public int? Success { get; set; }

    [Parameter]
    [SupplyParameterFromQuery]
    public int? Status { get; set; }

    bool? IsVerified = null;
    string? Result = null;

    protected override async Task OnInitializedAsync()
    {
        if (TrackId.HasValue)
        {
            var response = await PaymentApiClient.VerifyPaymentAsync(
                 new TrackIdRequest(TrackId.Value));

            IsVerified = response.IsSuccess;
        }

        if (Status.HasValue)
        {
            switch (Status.Value)
            {
                case (int)PaymentStatus.PaidVerified:
                    Result = "پرداخت شده - تایید";
                    break;
                case (int)PaymentStatus.PaidNotVerified:
                    Result = "پرداخت شده - تاییدنشده";
                    break;
                case (int)PaymentStatus.CancelledByUser:
                    Result = "لغو شده توسط کاربر";
                    break;
                case (int)PaymentStatus.InvalidCardNumber:
                    Result = "‌شماره کارت نامعتبر می‌باشد";
                    break;
                case (int)PaymentStatus.InsufficientBalance:
                    Result = "‌موجودی حساب کافی نمی‌باشد";
                    break;
                case (int)PaymentStatus.InvalidPassword:
                    Result = "رمز واردشده اشتباه می‌باشد";
                    break;
                case (int)PaymentStatus.InvalidCardIssuer:
                    Result = "‌صادرکننده‌ی کارت نامعتبر می‌باشد";
                    break;
                case (int)PaymentStatus.CardUnavailable:
                    Result = "‌کارت قابل دسترسی نمی‌باشد";
                    break;
                case (int)PaymentStatus.TooManyRequests:
                case (int)PaymentStatus.DailyOnlinePaymentLimitExceeded:
                case (int)PaymentStatus.DailyOnlinePaymentAmountExceeded:
                case (int)PaymentStatus.SwitchError:
                default:
                    Result = "خطای نامعلوم";
                    break;
            }
        }
    }
}
