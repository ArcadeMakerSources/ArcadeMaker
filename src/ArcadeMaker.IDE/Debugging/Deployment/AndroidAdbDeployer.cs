using System;
using ArcadeMaker.Core.Runtime;
using System.Diagnostics;

namespace ArcadeMaker.IDE.Debugging.Deployment;

/// <summary>
/// Allows deploying to Android devices, as long as "Developer Mode" is enabled in the Android device and it's connected to the PC,
/// and the adb tool is correctly installed in the IDE, and the debugger app is installed in the device.
/// </summary>
/// <param name="deviceName">The name of the device.</param>
/// <param name="serial">The serial string that specifies the device.</param>
class AndroidAdbDeployer(string deviceName, string serial) : IDeployer
{
    private const string DEBUGGER_APP_PACKAGE_NAME = "com.arcademaker.debugger";
    private const string REMOTE_TARGET_GAME_DATA_FILE_PATH = $"/storage/emulated/0/Android/data/{DEBUGGER_APP_PACKAGE_NAME}/gamedata.ampb";

    private Process? _logcatProcess;

    public void LaunchDebugger()
    {
        const string activityName = $"{DEBUGGER_APP_PACKAGE_NAME}.MainActivity";

        string adbArguments = $"-s {serial} shell am start -S -n {DEBUGGER_APP_PACKAGE_NAME}/{activityName}";

        ProcessStartInfo startInfo = new()
        {
            FileName = DeviceManager.AdbExePath,
            Arguments = adbArguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        string launchResult = ExecuteCommand(startInfo).Trim();
        if (launchResult.StartsWith("Error type 3", StringComparison.OrdinalIgnoreCase))
            MessageBox.Show(
@"While developing ArcadeMaker, the Android deployment can only work if the engine's Android project
was first deployed to the device. Build ArcadeMaker.Engines.MonoGame.Platforms.Android (in RELEASE mode it might work better)
and run it using the 'run without debugging' button in Visual Studio (or whichever IDE you use) and then try again.
Note that you need to do this every time you update something in the engine code (not in the game code) in order
to keep the engine code in the PC and in the Android device synced!",
                "Debugger is not installed in Android device", MessageBoxButtons.OK, MessageBoxIcon.Error);
        else
            InterceptDebugLogs();
    }

    public void SetGameDataFileContent(string localFilePath)
    {
        ProcessStartInfo startInfo = new()
        {
            FileName = DeviceManager.AdbExePath,
            Arguments = $"push \"{localFilePath}\" \"{REMOTE_TARGET_GAME_DATA_FILE_PATH}\"",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        ExecuteCommand(startInfo);
    }

    private void InterceptDebugLogs()
    {
        try
        {
            if (_logcatProcess is { HasExited: false })
                return;
        }
        catch (InvalidOperationException)
        {
            // nothing to do here; the "Process.HasExited" property, which we check
            // inside the try block, may throw an InvalidOperationException. when it
            // does, just relate to it as if it returned true.
        }

        // get the app's process ID
        //using Process getPid = new()
        //{
        //    StartInfo = new()
        //    {
        //        FileName = DeviceManager.AdbExePath,
        //        Arguments =
        //            $"shell \"while [ -z \"$(pidof -s {DEBUGGER_APP_PACKAGE_NAME})\" ]; do sleep 0.1; done && " +
        //            $"pidof -s {DEBUGGER_APP_PACKAGE_NAME}\"",
        //        RedirectStandardOutput = true,
        //        UseShellExecute = false,
        //        CreateNoWindow = true
        //    }
        //};
        //getPid.Start();
        //string pid_output = getPid.StandardOutput.ReadToEnd();
        //getPid.WaitForExit();
        //string PID = pid_output.Trim();

        ProcessStartInfo startInfo = new()
        {
            FileName = DeviceManager.AdbExePath,
            Arguments = "logcat -s mono-stdout:V DOTNET:V",//$"logcat --pid={PID} -s mono-stdout:V DOTNET:V",
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        try
        {
            using Process process = _logcatProcess = new() { StartInfo = startInfo };

            void OnOutput(object? s, DataReceivedEventArgs e)
            {
                if (e.Data is null)
                    return;
                
                int prefixIndex = e.Data.IndexOf(DebugConsole.ANDROID_DEBUG_MESSAGE_PREFIX);
                if (prefixIndex >= 0)
                    DebugConsole.SendDebugOutput(e.Data.Substring(prefixIndex + DebugConsole.ANDROID_DEBUG_MESSAGE_PREFIX.Length));
            }
            void OnDispose(object? s, EventArgs e)
            {
                process.OutputDataReceived -= OnOutput;
                process.Disposed -= OnDispose;
            }

            process.OutputDataReceived += OnOutput;
            process.Disposed += OnDispose;
            process.Start();
            process.BeginOutputReadLine();
            process.WaitForExit();
        }
        catch (Exception ex)
        {
            DebugConsole.SendDebugOutput($"--- An {ex.GetType().Name} was thrown from Android's debug logcat process, debug logs might not being shown ---");
        }
    }

    private static string ExecuteCommand(ProcessStartInfo startInfo)
    {
        using Process process = Process.Start(startInfo) ?? throw new Exception("No process resource is started.");
        string output = process.StandardOutput.ReadToEnd();
        string error = process.StandardError.ReadToEnd();
        process.WaitForExit();

        if (process.ExitCode != 0)
            throw new Exception(error);

        return string.IsNullOrWhiteSpace(error) ? output : error;
    }

    public override string ToString() => deviceName;
}
