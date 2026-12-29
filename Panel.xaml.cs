using System;
using System.Linq;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using System.Windows.Interop;
using System.Windows.Controls;
using Forms = System.Windows.Forms;
#if ENGINE
using DesktopSplitter.ViewModels;
using DesktopSplitter.Services;
using DesktopSplitter.Interop;
using DesktopSplitter.Models;
#endif
namespace PaneKiteX;
static class Entry
{
    [STAThread]
    static void Main(string[] args)
    {
#if ENGINE
        if (args.Contains("--check")) { MessageBox.Show("请使用预览版运行自检。"); return; }
#endif
        using var mutex = new Mutex(true, args.Contains("--check") ? null : "Local\\PaneKiteX_CN_V1", out bool first);
        if (!first) {
            if (!args.Contains("--background") && EventWaitHandle.TryOpenExisting("Local\\PaneKiteX_Show",out var signal))
                using(signal) signal.Set();
            return;
        }
#if ENGINE
  if(Process.GetProcessesByName("DesktopSplitter").Length>0){MessageBox.Show("请先退出原分屏面板，再打开屏鸢。");return;}
  var dll=Path.Combine(AppContext.BaseDirectory,"DesktopSplitter.dll");
  if(!File.Exists(dll)){MessageBox.Show("缺少分屏后端，请按说明配置或使用预览版。");return;}
  System.Runtime.Loader.AssemblyLoadContext.Default.LoadFromAssemblyPath(dll);
#endif
        Launch(args);
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    static void Launch(string[] args)
    {
        var app = new Application();
        app.Run(new Panel(args));
    }
}
public partial class Panel : Window
#if ENGINE
 ,IApplyConfirmer
#endif
{
    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr hwnd, int id, uint mod, uint key);
    [DllImport("user32.dll")] static extern bool PostMessageW(IntPtr hwnd, uint message, IntPtr wp, IntPtr lp);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindowW(string cls, string? title);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr GetPropW(IntPtr h, string k);
    readonly Forms.NotifyIcon tray = new();
    readonly DispatcherTimer poll = new() { Interval = TimeSpan.FromMilliseconds(350) };
    readonly string[] names = { "中屏 21:9", "中屏 16:9", "游戏宽屏 2560", "左右双屏", "上下双屏", "三列等宽", "左大右双", "四宫格", "四列等宽" };
    readonly int[] kinds = { 6, 6, 6, 0, 1, 2, 3, 4, 5 };
    int W = 3840, H = 1080, index;
    int[] widths = { }, heights = { };
    bool busy, ready, valid, hot = false;
    readonly EventWaitHandle showRequest = new(false,EventResetMode.AutoReset,"Local\\PaneKiteX_Show");
    bool exiting;
    void ExitPanel() { if (!busy) { exiting=true; Close(); } }
    Window? ask = null;
#if ENGINE
 MainViewModel vm=null!;
#endif
    static Brush ColorOf(string s) => new SolidColorBrush((Color)ColorConverter.ConvertFromString(s));
    public Panel(string[] args)
    {
        InitializeComponent();
        var ico = System.Drawing.Icon.ExtractAssociatedIcon(Environment.ProcessPath!)!;
        Logo.Source = Icon = Imaging.CreateBitmapSourceFromHIcon(ico.Handle, Int32Rect.Empty, System.Windows.Media.Imaging.BitmapSizeOptions.FromEmptyOptions());
        tray.Icon = ico; tray.Text = "屏鸢 · PaneKiteX";
        tray.ContextMenuStrip = new Forms.ContextMenuStrip();
        tray.ContextMenuStrip.Items.Add("打开屏鸢", null, (_, _) => ShowPanel());
#if ENGINE
        delayed=new Forms.ToolStripMenuItem("5 秒后截取实体屏到剪贴板");
        delayed.Click+=async(_,_)=>await DelayCapture();
        tray.ContextMenuStrip.Items.Add(delayed);
        tray.ContextMenuStrip.Items.Add("切回单屏并打开安装包",null,async (_,_)=>{ShowPanel();await OpenInstaller();});
        tray.ContextMenuStrip.Items.Add("查看运行报告",null,(_,_)=>{ShowPanel();Diagnostics(this);});
        tray.ContextMenuStrip.Items.Add(new Forms.ToolStripSeparator());
#endif
        tray.ContextMenuStrip.Items.Add("恢复单屏", null, async (_, _) => await Restore());
        tray.ContextMenuStrip.Items.Add("退出并恢复单屏", null, (_, _) => ExitPanel());
        tray.DoubleClick += (_, _) => ShowPanel(); tray.Visible = true;
        ConfigureKeys.Click+=(_,_)=>ShowPreferences();
        Defaults.Click += (_, _) => Reset();
        Apply.Click += async (_, _) => await Split();
        Back.Click += async (_, _) => await Restore();
        Layouts.ItemsSource = names;
        Layouts.SelectionChanged += (_, _) => { if (ready) Reset(); };
        Monitor.SelectionChanged += (_, _) => { if (ready) Reset(); };
        Loaded += (_, _) =>
        {
#if ENGINE
   vm=new MainViewModel(); vm.AttachConfirmer(this);
   foreach(var m in vm.Monitors)Monitor.Items.Add($"{m.DisplayLabel} · {m.CurrentWidth} × {m.CurrentHeight}");
   Monitor.SelectedIndex=Math.Max(0,vm.Monitors.IndexOf(vm.SelectedMonitor!));
   var h=new WindowInteropHelper(this).Handle;
   SetupKeys(h);
   InitGuard();
#else
            Monitor.Items.Add("模拟超宽屏 · 3840 × 1080"); Monitor.SelectedIndex = 0;
            Status.Text = "预览模式";
#endif
            Layouts.SelectedIndex = args.Contains("--standard") ? 1 : args.Contains("--three") ? 2 : 0;
            ready = true; Reset();
            poll.Tick += (_, _) => { UpdateLock(); if(showRequest.WaitOne(0)) ShowPanel(); }; poll.Start(); UpdateLock();
            if (args.Contains("--background")) Hide();
            if (args.Contains("--check")) { poll.Stop(); Dispatcher.InvokeAsync(() => Verify(args)); }
        };
        Closing += (_, e) =>
        {
            if (!exiting && !args.Contains("--check")) { e.Cancel=true; Hide(); return; }
            if (busy) { e.Cancel = true; exiting=false; ask?.Close(); return; }
#if ENGINE
   pending?.Cancel();keys?.Apply(Array.Empty<int>(),false);if(ready)vm.RevertOnExit();StopGuard();
#endif
            poll.Stop(); tray.Dispose(); showRequest.Dispose();
        };
    }
    async void Verify(string[] args)
    {
        string result = "PASS";
        try
        {
            BindingSet.SelfTest();
            for (int pass=0;pass<50;pass++)
            for (int i = 0; i < names.Length; i++)
            {
                Layouts.SelectedIndex = i;
                if (W == 3840 && H == 1080 && valid != (i is not (4 or 6 or 7))) throw new Exception(names[i]);
            }
            Layouts.SelectedIndex = 0;
            if (W == 3840 && H == 1080 && !widths.SequenceEqual(new[] { 660, 2520, 660 })) throw new Exception("21:9");
            await Task.Delay(450);
            if (args.Contains("--snapshot"))
            {
                var bitmap = new System.Windows.Media.Imaging.RenderTargetBitmap((int)ActualWidth, (int)ActualHeight, 96, 96, PixelFormats.Pbgra32);
                bitmap.Render(this);
                var png = new System.Windows.Media.Imaging.PngBitmapEncoder();
                png.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bitmap));
                using var f = File.Create("panel.png"); png.Save(f);
            }
        }
        catch (Exception e) { result = e.Message; }
        File.WriteAllText("check.txt", result);
        Close();
    }
    void ShowPanel() { Show(); WindowState = WindowState.Normal; Activate(); }

    void Reset()
    {
        index = Layouts.SelectedIndex;
        if (index < 0) return;
#if ENGINE
  if(Monitor.SelectedIndex<0||Monitor.SelectedIndex>=vm.Monitors.Count){Status.Text="未找到显示器";return;}
  var m=vm.Monitors[Monitor.SelectedIndex]; W=m.CurrentWidth;H=m.CurrentHeight;
  Mode.Text=$"{W} × {H}   ·   {m.CurrentRefreshHz} 赫兹";
#else
        Mode.Text = "3840 × 1080   ·   预览";
#endif
        int n = index switch { 3 or 4 => 2, 7 or 8 => 4, _ => 3 };
        int cols = index switch { 4 => 1, 6 or 7 => 2, _ => n };
        widths = Enumerable.Repeat(W / cols, n).ToArray(); heights = Enumerable.Repeat(H, n).ToArray();
        if (index < 3)
        {
            int mid = (int)Math.Round(H * (index == 0 ? 7.0 / 3 : index == 1 ? 16.0 / 9 : 64.0 / 27));
            widths = new[] { (W - mid) / 2, mid, W - mid - (W - mid) / 2 };
        }
        else widths[^1] += W % cols;
        if (index == 4 || index == 7) Array.Fill(heights, H / 2);
        if (index == 6) heights[1] = heights[2] = H / 2;
        Sizes.Children.Clear();
        for (int i = 0; i < n; i++)
        {
            int j = i; var group = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
            var a = new TextBox { Text = widths[i].ToString(), Width = 61, Padding = new Thickness(6) };
            var b = new TextBox { Text = heights[i].ToString(), Width = 61, Padding = new Thickness(6) };
            group.Children.Add(a); group.Children.Add(new TextBlock { Text = " × ", VerticalAlignment = VerticalAlignment.Center }); group.Children.Add(b);
            a.TextChanged += (_, _) => { int.TryParse(a.Text, out widths[j]); Draw(); };
            b.TextChanged += (_, _) => { int.TryParse(b.Text, out heights[j]); Draw(); };
            Sizes.Children.Add(group);
        }
        Draw();
    }
    void Draw()
    {
        Preview.Children.Clear(); Preview.ColumnDefinitions.Clear(); Preview.RowDefinitions.Clear();
        int cols = index switch { 4 => 1, 6 or 7 => 2, _ => widths.Length };
        int rows = index is 4 or 6 or 7 ? 2 : 1;
        GridLength Star(int x) => new(Math.Clamp(x, 1, 16384), GridUnitType.Star);
        for (int i = 0; i < cols; i++) Preview.ColumnDefinitions.Add(new ColumnDefinition { Width = Star(widths[i]) });
        for (int i = 0; i < rows; i++) Preview.RowDefinitions.Add(new RowDefinition { Height = Star(heights[index == 6 ? i + 1 : index == 7 ? i * 2 : i]) });
        valid = widths.Concat(heights).All(x => x >= 640 && x <= 16384) && widths.Take(cols).Sum() == W;
        for (int i = 0; i < widths.Length; i++)
        {
            int col = index == 6 && i == 2 ? 1 : i % cols, row = index == 6 && i == 2 ? 1 : i / cols;
            bool main = i == (index < 3 ? 1 : 0);
            valid &= widths[i] == widths[col] && (rows == 1 || index == 6 && i == 0 ? heights[i] == H :
             index == 7 ? heights[i] == heights[row * 2] && (long)heights[0] + heights[2] == H : (long)heights[^1] + heights[^2] == H);
            var cell = new Border
            {
                Background = ColorOf(main ? "#48E3CB" : "#304D72"),
                CornerRadius = new CornerRadius(6),
                Margin = new Thickness(3),
                Child = new TextBlock { Text = (main ? "主要区域" : "副屏") + $"\n{widths[i]} × {heights[i]}", Foreground = main ? ColorOf("#101D35") : Brushes.White, TextAlignment = TextAlignment.Center, VerticalAlignment = VerticalAlignment.Center, FontSize = 13 }
            };
            Grid.SetColumn(cell, col); Grid.SetRow(cell, row); if (index == 6 && i == 0) Grid.SetRowSpan(cell, 2); Preview.Children.Add(cell);
        }
        Note.Text = valid ? "" : rows == 2 && H < 1280 ? "高度不足 1280 像素" : $"尺寸不匹配 · {W} × {H} · 最小边长 640 像素";
        Apply.IsEnabled = hot && valid && !busy; Back.IsEnabled = Engine;
    }
    void Busy(bool state) {
        busy=state;
        if(state)pending?.Cancel();
        if(!state && restoreQueued){restoreQueued=false;Dispatcher.InvokeAsync(async()=>await Restore());} ConfigureKeys.IsEnabled = Options.IsEnabled = !state; Draw(); }
#if ENGINE
    async Task OpenInstaller()
    {
        if (busy) return;
        var dialog = new Microsoft.Win32.OpenFileDialog {
            Title = "选择安装包 · 切回单屏后打开", Filter = "安装包 (*.exe, *.msi)|*.exe;*.msi",
            CheckFileExists = true, Multiselect = false
        };
        if (dialog.ShowDialog(this) != true || busy) return;
        var file = dialog.FileName;
        if (Path.GetExtension(file).ToLowerInvariant() is not (".exe" or ".msi")) return;
        try {
            if (DisplayConfig.EnumerateVirtual().Count != 0) await Restore();
            Busy(true);
            Status.Text = "正在等待单屏稳定…";
            int stable = 0;
            for (int i=0; i<40 && stable<4; i++) {
                await Task.Delay(250);
                stable = DisplayConfig.EnumerateVirtual().Count==0 && Forms.Screen.AllScreens.Length==1
                    && Process.GetProcessesByName("dscomp").Length==0 ? stable+1 : 0;
            }
            if (stable<4) { Status.Text="未恢复单屏 · 已取消"; return; }
            Status.Text="已恢复单屏";
            await Task.Run(()=>{ using var child=Process.Start(new ProcessStartInfo(file) {
                UseShellExecute=true, WorkingDirectory=Path.GetDirectoryName(file)!
            }); });
        } catch(Exception e) { Status.Text="未打开安装包 · "+e.Message; }
        finally { Busy(false); }
    }
#endif
    async Task Split()
    {
#if ENGINE
  if(busy||!valid||!hot)return;
  Busy(true);Status.Text="正在配置显示器…";
  try{
   vm.SelectedMonitor=vm.Monitors[Monitor.SelectedIndex];
   vm.SelectedLayout=vm.Layouts.Single(l=>(int)l.Kind==kinds[index]);
   vm.ResetSegmentsCommand.Execute(null);
   for(int i=0;i<widths.Length;i++){int j=index<3&&i<2?1-i:i;vm.Segments[i].Set(widths[j],heights[j]);}
   if(!vm.CanApply||vm.Hiding.IntentOn){Status.Text="分屏组件或布局不可用";return;}
   Environment.SetEnvironmentVariable("PANEKITE_PHYSICAL_PRIMARY",Profile.Physical?"1":"0");
   keptSplit=false;ArmGuard();await vm.ApplyAsync(true);RefreshTarget();
   if(DisplayConfig.EnumerateVirtual().Count==0){StopGuard();Status.Text="未保留分屏";}else{running?.Set();Status.Text=managed?"分屏运行中":"分屏组件版本不匹配";
    if(keptSplit && !restoreQueued && Profile.LockOnSplit && center==2){
        if(StateOf(1)=="已启用" && NormalDesktop() && Send(0x831a,3))UpdateLock();
        if(center!=1)Status.Text="未能锁定中屏鼠标";
    }}
  }catch(Exception e){Status.Text="配置失败 · "+e.Message;}finally{Busy(false);}
#else
        await Task.CompletedTask;
#endif
    }
    async Task Restore()
    {
#if ENGINE
        pending?.Cancel();
        if(busy){restoreQueued=true;ask?.Close();return;}
        Busy(true);
        try{
            if(DisplayConfig.EnumerateVirtual().Count==0 && FindWindowW("DeskSplitCompositorWindow",null)==IntPtr.Zero){
                StopGuard();Status.Text="已是单屏";return;
            }
            running?.Reset();
            await vm.RevertAsync();
            if(DisplayConfig.EnumerateVirtual().Count==0){
                StopGuard();RefreshTarget();Status.Text="已恢复单屏";
            }else Status.Text="复位未完成";
        }catch(Exception){Status.Text="复位失败";}
        finally{restoreQueued=false;Busy(false);}
#else
        await Task.CompletedTask;
#endif
    }
#if ENGINE

 bool keptSplit;
 public bool ConfirmApply(string summary,int timeoutSeconds,CancellationToken ct){
  return Dispatcher.Invoke(()=>{
   if(restoreQueued)return false;
   bool keep=false;
   var win=new Window{Title="屏鸢 · 确认分屏",Width=430,Height=190,Topmost=true,ResizeMode=ResizeMode.NoResize,Background=Background,Foreground=Foreground,Icon=Icon,WindowStartupLocation=WindowStartupLocation.Manual,Left=SystemParameters.WorkArea.Left+(SystemParameters.WorkArea.Width-430)/2,Top=SystemParameters.WorkArea.Top+(SystemParameters.WorkArea.Height-190)/2};
   var target=DisplayConfig.EnumerateVirtual().OrderByDescending(m=>m.CurrentWidth).FirstOrDefault();
   if(target!=null){
       var scale=VisualTreeHelper.GetDpi(this);
       win.Left=(target.PositionX+target.CurrentWidth/2.0)/scale.DpiScaleX-215;
       win.Top=(target.PositionY+target.CurrentHeight/2.0)/scale.DpiScaleY-95;
       Left=win.Left+215-ActualWidth/2; Top=win.Top+95-ActualHeight/2;
   }
   ask=win;
   var root=new StackPanel{Margin=new Thickness(22)};
   var label=new TextBlock{FontSize=16,Margin=new Thickness(0,0,0,20)};
   var buttons=new StackPanel{Orientation=Orientation.Horizontal};
   var yes=new Button{Content="保留分屏",Style=(Style)FindResource(typeof(Button))};
   var no=new Button{Content="还原",Style=yes.Style};
   yes.Click+=(_,_)=>{keep=true;win.Close();};no.Click+=(_,_)=>win.Close();
   buttons.Children.Add(yes);buttons.Children.Add(no);root.Children.Add(label);root.Children.Add(buttons);win.Content=root;
   var t=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};
   int left=timeoutSeconds;
   void Update()=>label.Text=$"保留当前布局？{left} 秒后自动还原";
   Update();t.Tick+=(_,_)=>{if(--left<=0||ct.IsCancellationRequested)win.Close();else Update();};
   t.Start();try{win.ShowDialog();}finally{t.Stop();ask=null;}
   keptSplit=keep&&!ct.IsCancellationRequested;return keptSplit;
  });
 }
#endif
}
