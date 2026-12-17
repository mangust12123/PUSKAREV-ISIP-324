using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using PCBuilder.Models;
using PCBuilder.ViewModels;

namespace PCBuilder.Pages
{
    public partial class ComponentsPage : Page
    {
        public ComponentsPage()
        {
            InitializeComponent();
            LoadTypes();
            RefreshBuild();
        }

        private void LoadTypes()
        {
            using var ctx = new AppDbContext();
            CmbType.ItemsSource = ctx.ComponentTypes.ToList();
            CmbType.SelectedIndex = 0;
        }

        private void Type_Changed(object s, SelectionChangedEventArgs e)
        {
            LoadManufacturers();
            Apply_Filters(s, e);
        }

        private void LoadManufacturers()
        {
            if (CmbType.SelectedItem is not ComponentType t) return;
            using var ctx = new AppDbContext();
            var makers = new List<string> { "Все" };
            makers.AddRange(ctx.Components.Where(c => c.ComponentTypeId == t.Id)
                .Select(c => c.Manufacturer).Distinct().OrderBy(m => m));
            CmbMaker.ItemsSource = makers;
            CmbMaker.SelectedIndex = 0;
        }

        private void Apply_Filters(object s, RoutedEventArgs e)
        {
            if (CmbType.SelectedItem is not ComponentType t) return;
            using var ctx = new AppDbContext();
            var q = ctx.Components.Where(c => c.ComponentTypeId == t.Id).AsQueryable();

            if (CmbMaker.SelectedItem is string m && m != "Все")
                q = q.Where(c => c.Manufacturer == m);

            if (!string.IsNullOrWhiteSpace(TxtSearch.Text))
            {
                var s2 = TxtSearch.Text.ToLower();
                q = q.Where(c => c.Name.ToLower().Contains(s2) ||
                                 (c.Characteristics != null && c.Characteristics.ToLower().Contains(s2)));
            }

            LstComponents.ItemsSource = q.ToList();
        }

        private void Reset_Filters(object s, RoutedEventArgs e)
        {
            TxtSearch.Text = "";
            CmbMaker.SelectedIndex = 0;
        }

        private void Card_Click(object s, RoutedEventArgs e)
        {
            if (e.OriginalSource is ButtonBase b && b.Tag is Component c)
            {
                AppState.Set(c);
                RefreshBuild();
            }
        }

        private void Remove_Item(object s, RoutedEventArgs e)
        {
            if ((s as Button)?.Tag is Component c)
            {
                AppState.Selected.Remove(c);
                RefreshBuild();
            }
        }

        private void Clear_Build(object s, RoutedEventArgs e)
        {
            AppState.Clear();
            RefreshBuild();
        }

        private void RefreshBuild()
        {
            LstSelected.ItemsSource = AppState.Selected.ToList();
            TxtTotal.Text = $"Итого: {AppState.TotalPrice:N0} ₽";

            var issues = AppState.CheckCompatibility();
            var compatItems = new List<CompatItem>();

            foreach (var issue in issues)
            {
                var color = "#C084FC";
                if (issue.Contains("❌") || issue.Contains("Несовместимость") || issue.Contains("не подходит")
                    || issue.Contains("не тянет") || issue.Contains("не хватает") || issue.Contains("не поддерживает"))
                    color = "#EF4444";
                else if (issue.Contains("⚠️") || issue.Contains("Малый запас"))
                    color = "#F59E0B";
                else if (issue.Contains("✅") || issue.Contains("совместимы"))
                    color = "#10B981";

                compatItems.Add(new CompatItem { Text = issue, Color = color });
            }

            LstCompat.ItemsSource = compatItems;
        }

        private void Save_Build(object s, RoutedEventArgs e)
        {
            if (!AppState.Selected.Any())
            {
                MessageBox.Show("Сборка пуста");
                return;
            }

            var dlg = new SaveDialog(AppState.TotalPrice) { Owner = Window.GetWindow(this) };
            if (dlg.ShowDialog() == true)
            {
                using var ctx = new AppDbContext();
                var build = new SavedBuild
                {
                    BuildName = dlg.BuildName,
                    AuthorName = dlg.AuthorName,
                    TotalPrice = AppState.TotalPrice,
                    BuildComponents = AppState.Selected
                        .Select(c => new SavedBuildComponent { ComponentId = c.Id }).ToList()
                };
                ctx.SavedBuilds.Add(build);
                ctx.SaveChanges();

                var success = new SuccessDialog { Owner = Window.GetWindow(this) };
                success.ShowDialog();
            }
        }
    }

    public class CompatItem
    {
        public string Text { get; set; } = "";
        public string Color { get; set; } = "";
    }
}