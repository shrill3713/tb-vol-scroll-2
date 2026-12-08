param(
    [string]$ExecutablePath = 'bin/Release/tb-vol-scroll-2.exe',
    [string]$OutputDirectory = 'artifacts/standalone-check'
)
$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
$root = Join-Path $env:LOCALAPPDATA ('tb-vol-scroll-standalone-check-' + [Guid]::NewGuid().ToString('N'))
$bin = New-Item (Join-Path $root 'app') -ItemType Directory -Force
$exe = Join-Path $bin 'tb-vol-scroll-2.exe'
Copy-Item (Resolve-Path $ExecutablePath) $exe
$out = (New-Item $OutputDirectory -ItemType Directory -Force).FullName
$report = Join-Path $out 'standalone-results.txt'
"Windows: $([Environment]::OSVersion.VersionString)`nEXE SHA256: $((Get-FileHash $exe).Hash)`nApp folder: $root`nFiles: $((Get-ChildItem $bin).Name -join ', ')" | Set-Content $report
$p = Start-Process $exe -ArgumentList '--diagnostics', (Join-Path $root 'runtime.txt') -Wait -PassThru
if ($p.ExitCode -ne 0) { throw "EXE diagnostics failed: $($p.ExitCode)" }
Get-Content (Join-Path $root 'runtime.txt') | Add-Content $report
$p = Start-Process $exe -PassThru
try {
    Start-Sleep -Seconds 5
    $p.Refresh()
    if ($p.HasExited) { throw "Standalone EXE exited: $($p.ExitCode)" }
    if ($p.MainWindowTitle -match 'Exception|Error|Framework') { throw "Startup dialog: $($p.MainWindowTitle)" }
    "PASS: Actual EXE starts and stays running without config or DLL files. Window title: '$($p.MainWindowTitle)'" | Add-Content $report
} finally { if (!$p.HasExited) { Stop-Process -Id $p.Id -Force } }
$source = @'
using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
public static class StandaloneCheck {
 static Assembly app; static string log; static object settings; static int result = 1;
 const BindingFlags PublicStatic = BindingFlags.Public | BindingFlags.Static;
 static void Write(string s) { File.AppendAllText(log, s + Environment.NewLine); }
 static object Get(object o, string name) { return o.GetType().GetProperty(name).GetValue(o, null); }
 static void Set(object o, string name, object v) { o.GetType().GetProperty(name).SetValue(o, v, null); }
 static object Global(string name) { return app.GetType("tb_vol_scroll.Classes.Globals").GetProperty(name).GetValue(null, null); }
 static void Assert(bool b, string s) { if (!b) throw new Exception(s); Write("PASS: " + s); }
 static void Call(object o, string name) { o.GetType().GetMethod(name).Invoke(o, null); }
 [STAThread] public static int Main(string[] args) {
  log = args[1];
  try {
   app = Assembly.LoadFrom(args[0]);
   settings = app.GetType("tb_vol_scroll.Properties.Settings").GetProperty("Default", PublicStatic).GetValue(null, null);
   if (args[2] == "persist") {
    Assert((string)Get(settings,"InterfaceLanguage") == "ja", "Language survives a fresh process without app config");
    Assert((int)Get(settings,"NormalVolumeStep") == 7, "Custom volume step survives a fresh process without app config");
    Call(settings,"Reset"); Call(settings,"Save"); return 0;
   }
   Call(settings,"Reset");
   Assert((int)Get(settings,"NormalVolumeStep") == 5 && (int)Get(settings,"PreciseVolumeStep") == 1, "Compiled volume defaults load without app config");
   Assert((bool)Get(settings,"AltHotkeyEnabled") && !(bool)Get(settings,"CtrlHotkeyEnabled"), "Compiled hotkey defaults load without app config");
   Timer timer = new Timer(); timer.Interval = 1500; int ticks = 0;
   timer.Tick += async delegate {
    if (++ticks > 20) { Write("FAIL: Startup timeout"); timer.Stop(); Application.Exit(); return; }
    if (Global("AudioHandler") == null || Global("InputHandler") == null) return;
    timer.Stop();
    object device = null; object audio = null; double originalVolume = 0; bool originalMute = false;
    try {
     Assert((bool)app.GetType("tb_vol_scroll.Classes.Globals").GetProperty("AudioAvailable").GetValue(null,null), "Normal app initializes embedded audio library and default playback device");
     Assert((bool)Get(Global("InputHandler"),"InputEnabled"), "Normal app initializes embedded global mouse hook");
     var main = (Form)Global("MainForm");
     var tray = main.GetType().GetField("TrayNotifyIcon", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).GetValue(main) as NotifyIcon;
     Assert(tray != null && tray.Visible && tray.ContextMenuStrip.Items.Count > 0, "Tray icon and menu initialize");
     var loc = app.GetType("tb_vol_scroll.Classes.Localization");
     foreach (string code in new [] {"en","zh-CN","zh-TW","ja","ko","ru"}) {
      loc.GetMethod("SetLanguage").Invoke(null,new object[]{code});
      string text=(string)loc.GetMethod("Get").Invoke(null,new object[]{"Configuration"});
      Assert(!String.IsNullOrWhiteSpace(text) && (code=="en" || text!="Configuration"), "Embedded translation loads: " + code + " (" + text + ")");
      using (Form form=(Form)Activator.CreateInstance(app.GetType("tb_vol_scroll.Forms.ConfigurationForm"))) { form.Show(); Application.DoEvents(); form.GetType().GetField("isShowingDialog",BindingFlags.Instance | BindingFlags.NonPublic).SetValue(form,true); form.Close(); }
     }
     Write("PASS: Configuration dialog opens and closes in all six languages");
     audio=Global("AudioHandler"); device=Get(Get(audio,"AudioController"),"DefaultPlaybackDevice");
     originalVolume=(double)Get(device,"Volume"); originalMute=(bool)Get(device,"IsMuted");
     await (Task)audio.GetType().GetMethod("SetDeviceVolume").Invoke(audio,new object[]{device,50});
     object input=Global("InputHandler");
     var handler=input.GetType().GetMethod("HandleMouseWheelScroll",BindingFlags.Instance | BindingFlags.NonPublic);
     var directionType=handler.GetParameters()[0].ParameterType;
     await (Task)handler.Invoke(input,new object[]{Enum.Parse(directionType,"Up")});
     Assert((int)Get(audio,"FriendlyVolume")==55, "Scroll handler adjusts volume by 5%");
     input.GetType().GetField("isAltDown",BindingFlags.NonPublic | BindingFlags.Instance).SetValue(input,true);
     await (Task)handler.Invoke(input,new object[]{Enum.Parse(directionType,"Down")});
     Assert((int)Get(audio,"FriendlyVolume")==54, "ALT scroll handler adjusts volume by 1%");
     input.GetType().GetField("isAltDown",BindingFlags.NonPublic | BindingFlags.Instance).SetValue(input,false);
     Set(settings,"CtrlHotkeyEnabled",true);
     input.GetType().GetField("isCtrlDown",BindingFlags.NonPublic | BindingFlags.Instance).SetValue(input,true);
     await (Task)handler.Invoke(input,new object[]{Enum.Parse(directionType,"Down")});
     Assert((bool)Get(device,"IsMuted"), "CTRL down handler mutes");
     await (Task)handler.Invoke(input,new object[]{Enum.Parse(directionType,"Up")});
     Assert(!(bool)Get(device,"IsMuted"), "CTRL up handler unmutes");
     Set(settings,"InterfaceLanguage","ja"); Set(settings,"NormalVolumeStep",7); Call(settings,"Save");
     Write("PASS: Settings save without app config"); result=0;
    } catch(Exception e) { Write("FAIL: " + e.ToString()); }
    {
     try { if(device!=null) { await (Task)audio.GetType().GetMethod("SetDeviceVolume").Invoke(audio,new object[]{device,originalVolume}); await (Task)audio.GetType().GetMethod("SetDeviceMute").Invoke(audio,new object[]{device,originalMute}); } } catch(Exception e) { Write("RESTORE ERROR: " + e); result=1; }
     if(Global("InputHandler")!=null) Call(Global("InputHandler"),"UnhookAll");
     Application.Exit();
    }
   };
   EventHandler idle = null; idle = delegate { Application.Idle -= idle; timer.Start(); }; Application.Idle += idle;
   app.EntryPoint.Invoke(null,new object[]{new string[0]});
   return result;
  } catch(Exception e) { Write("FAIL: " + e.ToString()); return 1; }
 }
}
'@
$runner = Join-Path $root 'StandaloneCheck.exe'
Add-Type -TypeDefinition $source -ReferencedAssemblies System.Windows.Forms,System.Drawing,System.Core -OutputAssembly $runner -OutputType WindowsApplication
foreach ($mode in 'initial','persist') {
    $p = Start-Process $runner -ArgumentList $exe,$report,$mode -PassThru
    if (!$p.WaitForExit(60000)) { Stop-Process -Id $p.Id -Force; throw "Harness timed out: $mode" }
    if ($p.ExitCode -ne 0) { Get-Content $report; throw "Harness failed: $mode ($($p.ExitCode))" }
}
if (@(Get-ChildItem $bin).Count -ne 1) { throw 'Unexpected companion files generated' }
'PASS: App folder still contains only the EXE. Audio volume and mute restored.' | Add-Content $report
Get-Content $report
