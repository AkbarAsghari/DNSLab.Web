namespace DNSLab.Web.API.Billing.Enums;

public enum InvoiceStatus
{
    Created = 1,
    ReadyForPayment = 2,
    ProcessingPayment = 3,
    Paid = 4,
    Expired = 5
}
