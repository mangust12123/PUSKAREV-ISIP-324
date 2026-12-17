using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PCBuilder.Models
{
    [Table("Components")]
    public partial class Component
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(200)] public string Name { get; set; } = null!;
        public int ComponentTypeId { get; set; }
        [ForeignKey(nameof(ComponentTypeId))] public ComponentType? ComponentType { get; set; }
        [Required, MaxLength(100)] public string Manufacturer { get; set; } = null!;
        public double Price { get; set; }
        [MaxLength(50)] public string? Socket { get; set; }
        [MaxLength(50)] public string? FormFactor { get; set; }
        [MaxLength(50)] public string? RamType { get; set; }
        public int? PowerConsumption { get; set; }
        public int? PsuPower { get; set; }
        public string? Characteristics { get; set; }
    }
}