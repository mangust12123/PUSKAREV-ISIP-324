using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PCBuilder.Models
{
    [Table("SavedBuildComponents")]
    public class SavedBuildComponent
    {
        [Key] public int Id { get; set; }
        public int SavedBuildId { get; set; }
        [ForeignKey(nameof(SavedBuildId))] public SavedBuild SavedBuild { get; set; }
        public int ComponentId { get; set; }
        [ForeignKey(nameof(ComponentId))] public Component Component { get; set; }
    }
}