using DNSLab.Application.Coupon.DTOs;
using DNSLab.Web.API.Billing.DTOs;
using DNSLab.Web.API.Billing.Enums;
using DNSLab.Web.API.Common.Result;
using DNSLab.Web.API.Coupon;
using DNSLab.Web.API.ReverseProxy;
using DNSLab.Web.API.Subscription;
using DNSLab.Web.API.Wallet;
using DNSLab.Web.API.Wallet.DTOs;
using Microsoft.AspNetCore.Components;

namespace DNSLab.Web.Components.Dialogs.Invoice;

partial class InvoiceDialog
{
    [Inject] public IWalletApiClient WalletApiClient { get; set; }
    [Inject] public ISubscriptionApiClient SubscriptionApiClient { get; set; }
    [Inject] public IReverseProxyTrafficApiClient ReverseProxyTrafficApiClient { get; set; }
    [Inject] public ICouponApiClient CouponApiClient { get; set; }
    [Inject] public ISnackbar Snackbar { get; set; }
    [Inject] public NavigationManager _NavigationManager { get; set; }

    [Parameter] public InvoiceType InvoiceType { get; set; }

    [Parameter] public int Amount { get; set; }

    [Parameter] public int? Traffic { get; set; }

    [Parameter] public int? PlanId { get; set; }
    [Parameter] public int? DiscountId { get; set; }

    [Parameter] public int? TopupAmount { get; set; }

    [CascadingParameter] IMudDialogInstance _MudDialog { get; set; }

    bool _UseWallet { get; set; } = false;

    WalletResponse _MyWallet { get; set; }
    protected override async Task OnInitializedAsync()
    {
        if (InvoiceType == InvoiceType.WalletCharge)
        {
            await Purchass();
        }
        else
        {
            var response = await WalletApiClient.GetWalletAsync();

            if (response.IsSuccess)
            {
                _MyWallet = response.Value!;
            }
        }

    }

    string _CouponCode { get; set; } = String.Empty;
    long _CouponDiscountAmount { get; set; } = 0;
    async Task ProcessCouponCode()
    {
        var response = await CouponApiClient.ValidateAsync(
            new ValidateCouponRequest(_CouponCode, Amount));

        if (response.IsSuccess)
        {
            _CouponDiscountAmount = response.Value!.DiscountAmount;
        }
        else
        {
            _CouponDiscountAmount = 0;
            Snackbar.Add(response.Error!.Message, Severity.Warning);
        }
    }

    async Task Purchass()
    {
        Result<InvoiceCreationResponse>? response = null;

        switch (InvoiceType)
        {
            case InvoiceType.SubscriptionPurchase:
                response = await SubscriptionApiClient.PurchaseSubscribeAsync(
                    new PurchaseSubscriptionRequest(PlanId!.Value, DiscountId!.Value, _UseWallet, _CouponCode));
                break;
            case InvoiceType.WalletCharge:
                response = await WalletApiClient.TopupAsync(new PurchaseTopupRequest(TopupAmount!.Value));
                break;
            case InvoiceType.AdditionalTraffic:
                response = await ReverseProxyTrafficApiClient.PurchaseAdditionalTrafficAsync(
                    new PurchaseAdditionalTrafficRequest(Traffic!.Value, _UseWallet, _CouponCode));
                break;
        }

        if (response is not null)
        {
            if (response.IsSuccess)
            {
                if (response.Value!.IsComplete)
                {
                    Snackbar.Add("پرداخت با موفقیت انجام شد", Severity.Success);
                    _MudDialog.Close();
                }
                else
                {
                    _NavigationManager.NavigateTo(response.Value!.PaymentUrl!, true);
                }
            }
            else
            {
                Snackbar.Add(response.Error!.Message, Severity.Warning);
            }
        }
    }
}
