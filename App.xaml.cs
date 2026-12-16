using System.Configuration;
using System.Data;
using System.IO;
using System.Windows;

namespace trpo_11
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var dir = GetProjectDirectory();
            if (dir != null)
            {
                var path = Path.Combine(dir, "Products");
                Directory.CreateDirectory(path);
                path = Path.Combine(dir, "Reports");
                Directory.CreateDirectory(path);
            }
        }

        public static string? GetProjectDirectory()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);

            while (dir != null && !dir.GetFiles("*.csproj").Any())
            {
                dir = dir.Parent;
            }

            return dir?.FullName;
        }
    }
}
