using Microsoft.UI.Xaml;
using System;
using System.Reflection;
using System.Threading.Tasks;
using BluetoothManager.Services;

namespace BluetoothManager
{
    public partial class App : Application
    {
        public static Window MainWindow { get; set; } = null!;
        public static Microsoft.Windows.ApplicationModel.Resources.ResourceLoader ResLoader { get; set; } = null!;

        /// <summary>True in Debug builds — fixed Store screenshot window size.</summary>
        public static bool IsDemoMode
        {
            get
            {
#if DEBUG
                return true;
#else
                return false;
#endif
            }
        }

        public App()
        {
            // Install diagnostics first so failures during XAML/language startup are not silent.
            AppLog.Initialize(GetAppVersion());
            UnhandledException += (_, args) =>
                AppLog.Error("App", "Application.UnhandledException", args.Exception);
            AppDomain.CurrentDomain.UnhandledException += (_, args) =>
                AppLog.Error("App", "AppDomain.UnhandledException", args.ExceptionObject as Exception);
            TaskScheduler.UnobservedTaskException += (_, args) =>
            {
                AppLog.Error("App", "TaskScheduler.UnobservedTaskException", args.Exception);
                args.SetObserved();
            };

            LocalizationHelper.ApplyWindowsLanguage();
            InitializeComponent();
            ResLoader = new Microsoft.Windows.ApplicationModel.Resources.ResourceLoader();
        }

        private static string GetAppVersion()
        {
            try
            {
                var v = Windows.ApplicationModel.Package.Current.Id.Version;
                return $"{v.Major}.{v.Minor}.{v.Build}.{v.Revision}";
            }
            catch
            {
                return Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "unknown";
            }
        }

        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            MainWindow = new MainWindow();
            ThemeHelper.ApplyTheme(AppSettings.Theme);
            MainWindow.Activate();

            if (IsDemoMode)
            {
                IntPtr hwnd = WinRT.Interop.WindowNative.GetWindowHandle(MainWindow);
                Microsoft.UI.WindowId windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hwnd);
                var appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId);
                // Typical Microsoft Store desktop screenshot size
                appWindow?.Resize(new Windows.Graphics.SizeInt32(1366, 768));
            }
        }
    }
}
