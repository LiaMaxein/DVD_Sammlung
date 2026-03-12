using System.Windows;

namespace DVD_Sammlung
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            var resources = new ResourceDictionary();
            resources.Source = new System.Uri("Resources/Styles.xaml", System.UriKind.Relative);
            this.Resources.MergedDictionaries.Add(resources);
            
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
        }
    }
}