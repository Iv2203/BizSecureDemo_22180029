using System.ComponentModel.DataAnnotations;

namespace BizSecureDemo_22180029.ViewModels
{
    public class CreateOrderVm
    {
        [Required, MaxLength(80)] //300
        public string Title { get; set; } = "";
        [Required]
        public decimal Amount { get; set; }
    }

}
