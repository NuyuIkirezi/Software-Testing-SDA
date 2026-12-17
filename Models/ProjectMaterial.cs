using System.ComponentModel.DataAnnotations;

namespace SDAConstructionManagementSystem.Models;

public class ProjectMaterial
{
    public int ProjectId { get; set; }
    public Project? Project { get; set; }

    public int MaterialId { get; set; }
    public Material? Material { get; set; }

    [Range(typeof(decimal), "0.001", "79228162514264337593543950335", ErrorMessage = "Quantity must be greater than zero.")]
    public decimal Quantity { get; set; }

    [DataType(DataType.Date)]
    public DateTime AssignedDate { get; set; } = DateTime.Today;
}
