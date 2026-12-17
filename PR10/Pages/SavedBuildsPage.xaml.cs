using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using PCBuilder.Models;

namespace PCBuilder.Pages
{
    public partial class SavedBuildsPage : Page
    {
        public SavedBuildsPage() { InitializeComponent(); Load(); }

        private void Load()
        {
            using var ctx = new AppDbContext();
            LstBuilds.ItemsSource = ctx.SavedBuilds
                .Include(b => b.BuildComponents).ThenInclude(bc => bc.Component)
                .Include(b => b.BuildComponents).ThenInclude(bc => bc.Component.ComponentType)
                .OrderByDescending(b => b.CreatedAt).ToList();
            TxtDetail.Text = "";
        }

        private void Show_Detail(object s, SelectionChangedEventArgs e)
        { if (LstBuilds.SelectedItem is SavedBuild b) TxtDetail.Text = b.SummaryText; }

        private void Delete_Build(object s, RoutedEventArgs e)
        {
            if (LstBuilds.SelectedItem is not SavedBuild b) return;
            using var ctx = new AppDbContext();
            ctx.SavedBuildComponents.RemoveRange(b.BuildComponents);
            ctx.SavedBuilds.Remove(b);
            ctx.SaveChanges();
            Load();
        }
    }
}