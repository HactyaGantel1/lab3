using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Study.Lab3.Storage.Models.VegetableWarehouse;

/// <summary>
/// Овощной товар на складе
/// </summary>
public class VegetableProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public Guid IsnVegetableProduct { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; }

    [Required]
    [MaxLength(100)]
    public string Variety { get; set; }

    [Required]
    [MaxLength(100)]
    public string CountryOfOrigin { get; set; }

    [Required]
    [Range(0, 1000000)]
    public decimal PricePerKg { get; set; }

    [Required]
    [Range(0, 1000000)]
    public decimal QuantityKg { get; set; }
}