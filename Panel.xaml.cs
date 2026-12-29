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
        using var mutex = new Mutex(true, "Local\\PaneKiteX_CN_V1", out bool first);
        if (!first) { MessageBox.Show("屏鸢已运行，请双击托盘图标。"); return; }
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
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindowW(string cls, string? title);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr GetPropW(IntPtr h, string k);
    readonly Forms.NotifyIcon tray = new();
    readonly DispatcherTimer poll = new() { Interval = TimeSpan.FromMilliseconds(350) };
    readonly string[] names = { "中屏 21:9", "中屏 16:9", "游戏宽屏 2560", "左右双屏", "上下双屏", "三列等宽", "左大右双", "四宫格", "四列等宽" };
    readonly int[] kinds = { 6, 6, 6, 0, 1, 2, 3, 4, 5 };
    int W = 3840, H = 1080, index;
    int[] widths = { }, heights = { };
    bool busy, ready, valid, hot = false;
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
        tray.ContextMenuStrip.Items.Add("恢复单屏", null, async (_, _) => await Restore());
        tray.ContextMenuStrip.Items.Add("退出并恢复单屏", null, (_, _) => Close());
        tray.DoubleClick += (_, _) => ShowPanel(); tray.Visible = true;
        Tray.Click += (_, _) => Hide();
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
   hot=RegisterHotKey(h,819,0x4003,0x77);
   HwndSource.FromHwnd(h)!.AddHook(HandleKey);
   Status.Text=hot?"应用后请在倒计时结束前保留设置。关闭窗口将恢复单屏。":"恢复快捷键已被占用，请先释放 Ctrl+Alt+F8。";
#else
            Monitor.Items.Add("模拟超宽屏 · 3840 × 1080"); Monitor.SelectedIndex = 0;
            Status.Text = "预览版 · 可编辑布局，不会更改显示设置。";
#endif
            Layouts.SelectedIndex = args.Contains("--standard") ? 1 : args.Contains("--three") ? 2 : 0;
            ready = true; Reset();
            poll.Tick += (_, _) => UpdateLock(); poll.Start(); UpdateLock();
            if (args.Contains("--check")) Dispatcher.InvokeAsync(() => Verify(args));
        };
        Closing += (_, e) =>
        {
            if (busy) { e.Cancel = true; ask?.Close(); return; }
#if ENGINE
   if(ready)vm.RevertOnExit();
#endif
            poll.Stop(); tray.Dispose();
        };
    }
    async void Verify(string[] args)
    {
        string result = "PASS";
        try
        {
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
    void UpdateLock()
    {
        var h = FindWindowW("DeskSplitCompositorWindow", null);
        Lock.Text = (h == IntPtr.Zero ? 0 : GetPropW(h, "TripleScreenCenter").ToInt32()) switch
        {
            1 => "鼠标已锁中屏   Ctrl + Alt + F9 解锁",
            2 => "可自由跨屏   Ctrl + Alt + F9 锁定",
            3 => "鼠标快捷键被占用",
            _ => h == IntPtr.Zero ? "未分屏" : "分屏运行中"
        };
    }
    void Reset()
    {
        index = Layouts.SelectedIndex;
        if (index < 0) return;
#if ENGINE
  if(Monitor.SelectedIndex<0||Monitor.SelectedIndex>=vm.Monitors.Count){Status.Text="未找到物理屏，请重新打开。";return;}
  var m=vm.Monitors[Monitor.SelectedIndex]; W=m.CurrentWidth;H=m.CurrentHeight;
  Mode.Text=$"{W} × {H}   ·   {m.CurrentRefreshHz} Hz";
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
                Child = new TextBlock { Text = (main ? "主屏" : "副屏") + $"\n{widths[i]} × {heights[i]}", Foreground = main ? ColorOf("#101D35") : Brushes.White, TextAlignment = TextAlignment.Center, VerticalAlignment = VerticalAlignment.Center, FontSize = 13 }
            };
            Grid.SetColumn(cell, col); Grid.SetRow(cell, row); if (index == 6 && i == 0) Grid.SetRowSpan(cell, 2); Preview.Children.Add(cell);
        }
        Note.Text = valid ? "" : rows == 2 && H < 1280 ? "此布局需至少 1280 像素高度，当前屏幕请选单行布局。" : $"请铺满 {W} × {H}，同行同高、同列同宽，每边至少 640 像素。";
        Apply.IsEnabled = hot && valid && !busy; Back.IsEnabled = hot && !busy;
    }
    void Busy(bool state) { busy = state; Options.IsEnabled = Defaults.IsEnabled = Tray.IsEnabled = !state; Draw(); }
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
   if(!vm.CanApply||vm.Hiding.IntentOn){Status.Text="请检查驱动、合成器和尺寸，关闭隐藏物理屏选项。";return;}
   await vm.ApplyAsync(true);
   Status.Text=DisplayConfig.EnumerateVirtual().Count>0?"分屏运行中。需要单屏时按 Ctrl + Alt + F8。":"未保留分屏。请检查驱动或重新应用。";
  }catch(Exception e){Status.Text="配置失败 · "+e.Message;}finally{Busy(false);}
#else
        await Task.CompletedTask;
#endif
    }
    async Task Restore()
    {
#if ENGINE
  if(busy){ask?.Close();return;}
  Busy(true);
  try{await vm.RevertAsync();Status.Text=DisplayConfig.EnumerateVirtual().Count==0?"已恢复单屏。":"尚未恢复，请再次尝试。";}
  finally{Busy(false);}
#else
        await Task.CompletedTask;
#endif
    }
#if ENGINE
 IntPtr HandleKey(IntPtr h,int msg,IntPtr w,IntPtr l,ref bool handled){
  if(msg==0x312&&w.ToInt32()==819){handled=true;Dispatcher.InvokeAsync(async ()=>{
   for(int i=0;busy&&i<150;i++){ask?.Close();await Task.Delay(150);}
   if(!busy&&DisplayConfig.EnumerateVirtual().Count>0)await Restore();
  });}return IntPtr.Zero;
 }
 public bool ConfirmApply(string summary,int timeoutSeconds,CancellationToken ct){
  return Dispatcher.Invoke(()=>{
   bool keep=false;
   var win=new Window{Title="屏鸢 · 确认分屏",Width=430,Height=190,Topmost=true,ResizeMode=ResizeMode.NoResize,Background=Background,Foreground=Foreground,Icon=Icon,WindowStartupLocation=WindowStartupLocation.Manual,Left=SystemParameters.WorkArea.Left+(SystemParameters.WorkArea.Width-430)/2,Top=SystemParameters.WorkArea.Top+(SystemParameters.WorkArea.Height-190)/2};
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
   return keep&&!ct.IsCancellationRequested;
  });
 }
#endif
}



