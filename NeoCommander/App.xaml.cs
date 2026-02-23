using System.Windows;

namespace NeoCommander
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Configure global exception handling
            DispatcherUnhandledException += (sender, args) =>
            {
                MessageBox.Show($"Error: {args.Exception.Message}", "NeoCommander Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                args.Handled = true;
            };
        }
    }
}
