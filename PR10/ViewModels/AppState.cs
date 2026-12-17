using System.Collections.Generic;
using System.Linq;
using PCBuilder.Models;
using PCBuilder.Services;

namespace PCBuilder.ViewModels
{
    public static class AppState
    {
        public static readonly List<Component> Selected = new();
        public static double TotalPrice => Selected.Sum(c => c.Price);

        public static Component GetByType(int typeId) =>
            Selected.FirstOrDefault(c => c.ComponentTypeId == typeId);

        public static void Set(Component c)
        {
            Selected.RemoveAll(x => x.ComponentTypeId == c.ComponentTypeId);
            Selected.Add(c);
        }

        public static void Clear() => Selected.Clear();

        public static List<string> CheckCompatibility() =>
            CompatibilityChecker.CheckAllCompatibility(
                GetByType(1), GetByType(2), GetByType(3),
                GetByType(4), GetByType(5), GetByType(6), GetByType(7));
    }
}