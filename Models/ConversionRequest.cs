using System.ComponentModel.DataAnnotations;
namespace UnitConversionAPI.Models;

public class ConversionRequest
{
    [Required]
    [Range(-1000000, 1000000)]
    public double Value { get; set; }

    [Required(ErrorMessage = "FromUnit is required")]
    public string FromUnit { get; set; }

    [Required(ErrorMessage = "ToUnit is required")]
    public string ToUnit { get; set; }
}
