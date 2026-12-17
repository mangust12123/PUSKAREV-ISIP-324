using System.Linq;

namespace PCBuilder.Models
{
    public partial class SavedBuild
    {
        public string SummaryText
        {
            get
            {
                if (BuildComponents == null || !BuildComponents.Any())
                    return "Компоненты не загружены";
                var lines = BuildComponents
                    .OrderBy(b => b.Component.ComponentTypeId)
                    .Select(b => $"  • {b.Component.ComponentType?.Name}: {b.Component.Name} — {b.Component.Price:N0} ₽");
                return $"Сборка: {BuildName}\nАвтор: {AuthorName}\nДата: {CreatedAt:dd.MM.yyyy HH:mm}\n\n"
                     + string.Join("\n", lines) + $"\n\nИтого: {TotalPrice:N0} ₽";
            }
        }
    }
}