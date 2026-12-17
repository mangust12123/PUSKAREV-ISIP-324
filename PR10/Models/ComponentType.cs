using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PCBuilder.Models
{
    [Table("ComponentTypes")]
    public class ComponentType
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(100)] public string Name { get; set; }
        public virtual ICollection<Component> Components { get; set; }
    }
}