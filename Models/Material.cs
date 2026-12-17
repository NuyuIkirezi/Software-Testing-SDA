using System.ComponentModel.DataAnnotations;

namespace SDAConstructionManagementSystem.Models;

public class Material
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "79228162514264337593543950335", ErrorMessage = "Quantity cannot be negative.")]
    public decimal QuantityInStock { get; set; }

    [Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "Unit price must be greater than zero.")]
    [DataType(DataType.Currency)]
    public decimal UnitPrice { get; set; }

    public ICollection<ProjectMaterial> ProjectMaterials { get; set; } = new List<ProjectMaterial>();
}
