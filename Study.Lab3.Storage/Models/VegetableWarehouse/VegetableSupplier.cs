using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Study.Lab3.Storage.Models.VegetableWarehouse;

/// <summary>
/// Поставщик овощебазы
/// </summary>
public class VegetableSupplier
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public Guid IsnVegetableSupplier { get; set; }

    [Required]
    [MaxLength(150)]
    public string CompanyName { get; set; }

    [Required]
    [MaxLength(100)]
    public string ContactPerson { get; set; }

    [Required]
    [MaxLength(20)]
    public string Phone { get; set; }

    [MaxLength(255)]
    public string Email { get; set; }
}