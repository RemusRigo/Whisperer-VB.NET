Imports Microsoft.VisualBasic.ApplicationServices

Namespace My
   ' The following events are available for MyApplication:
   ' Startup: Raised when the application starts, before the startup form is created.
   ' Shutdown: Raised after all application forms are closed. This event is not raised if the application terminates abnormally.
   ' UnhandledException: Raised if the application encounters an unhandled exception.
   ' StartupNextInstance: Raised when launching a single-instance application and the application is already active.
   ' NetworkAvailabilityChanged: Raised when the network connection is connected or disconnected.

   ' **NEW** ApplyApplicationDefaults: Raised when the application queries default values to be set for the application.

   ' Example:
   ' Private Sub MyApplication_ApplyApplicationDefaults(sender As Object, e As ApplyApplicationDefaultsEventArgs) Handles Me.ApplyApplicationDefaults
   '
   '   ' Setting the application-wide default Font:
   '   e.Font = New Font(FontFamily.GenericSansSerif, 12, FontStyle.Regular)
   '
   '   ' Setting the HighDpiMode for the Application:
   '   e.HighDpiMode = HighDpiMode.PerMonitorV2
   '
   '   ' If a splash dialog is used, this sets the minimum display time:
   '   e.MinimumSplashScreenDisplayTime = 4000
   ' End Sub

   Partial Friend Class MyApplication

   End Class

#If NETFRAMEWORK Then
   ' .NET Framework has no MyApplication.HighDpiMode, but the auto-generated Application.Designer.vb
   ' sets it (Me.HighDpiMode = HighDpiMode.DpiUnaware). These stand-ins let that line compile on net48;
   ' they do nothing (DPI awareness on net48 comes from app.manifest / app.config).
   Partial Friend Class MyApplication
      Friend Property HighDpiMode As HighDpiMode
   End Class

   Friend Enum HighDpiMode
      DpiUnaware = 0
      SystemAware = 1
      PerMonitor = 2
      PerMonitorV2 = 3
      DpiUnawareGdiScaled = 4
   End Enum
#End If

End Namespace
