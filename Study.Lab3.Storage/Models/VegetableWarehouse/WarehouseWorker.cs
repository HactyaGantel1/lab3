using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Study.Lab3.Storage.Models.VegetableWarehouse;

/// <summary>
/// Работник овощебазы
/// </summary>
public class WarehouseWorker
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public Guid IsnWarehouseWorker { get; set; }

    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; }

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; }

    [Required]
    [MaxLength(100)]
    public string Position { get; set; }

    [Required]
    [Range(0, 10000000)]
    public decimal Salary { get; set; }
}