using System.ComponentModel.DataAnnotations;

namespace DNSLab.Web.API.ReverseProxy.Enums;

public enum ReverseProxyTrafficType
{
    [Display(Name = "پلن")]
    Plan = 1,
    [Display(Name = "رایگان")] 
    Free,
    [Display(Name = "اضافه")] 
    Addon,
    [Display(Name = "هدیه")]
    Gift
}
