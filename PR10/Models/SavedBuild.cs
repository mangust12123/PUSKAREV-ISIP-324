using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PCBuilder.Models
{
    [Table("SavedBuilds")]
    public partial class SavedBuild
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(200)] public string BuildName { get; set; } = null!;
        [Required, MaxLength(100)] public string AuthorName { get; set; } = null!;
        public double TotalPrice { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public virtual ICollection<SavedBuildComponent>? BuildComponents { get; set; }
    }
}