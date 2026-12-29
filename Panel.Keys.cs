using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Forms=System.Windows.Forms;
namespace PaneKiteX;
internal static class LoginStart {
    const string Run=@"Software\Microsoft\Windows\CurrentVersion\Run", Name="PaneKiteX";
    static string Command=>"\""+Environment.ProcessPath+"\" --background";
    public static bool Enabled(){
        using var key=Microsoft.Win32.Registry.CurrentUser.OpenSubKey(Run);
        return Matches(key?.GetValue(Name));
    }
    static bool Matches(object? current){
        if(current==null)return false;
        if(string.Equals(current as string,Command,StringComparison.OrdinalIgnoreCase))return true;
        throw new IOException("已有同名启动项");
    }
    public static void Set(bool enabled){
        using var key=Microsoft.Win32.Registry.CurrentUser.CreateSubKey(Run);
        if(Matches(key.GetValue(Name))==enabled)return;
        if(enabled)key.SetValue(Name,Command);else key.DeleteValue(Name,false);
    }
}
public partial class Panel {
    [DllImport("user32.dll")]static extern bool UnregisterHotKey(IntPtr h,int id);
    [DllImport("user32.dll")]static extern IntPtr SendMessageTimeoutW(IntPtr h,uint msg,IntPtr w,IntPtr l,uint flags,uint ms,out IntPtr result);
    [StructLayout(LayoutKind.Sequential)]struct ClipRect{ public int Left,Top,Right,Bottom; }
    [DllImport("user32.dll")]static extern bool GetClipCursor(out ClipRect r);
    [DllImport("user32.dll")]static extern IntPtr OpenInputDesktop(uint flags,bool inherit,uint access);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern bool GetUserObjectInformationW(IntPtr h,int n,System.Text.StringBuilder name,int len,out int size);
    [DllImport("user32.dll")]static extern bool CloseDesktop(IntPtr desk);
    static bool NormalDesktop(){
        var d=OpenInputDesktop(0,false,1);
        if(d==IntPtr.Zero)return false;
        try{
            var name=new System.Text.StringBuilder(256);
            return GetUserObjectInformationW(d,2,name,512,out _) && string.Equals(name.ToString(),"Default",StringComparison.OrdinalIgnoreCase);
        }finally{CloseDesktop(d);}
    }
    static readonly string profileFile=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PaneKiteX","settings.json");
    internal KeyProfile Profile=KeyProfile.Default;
    internal bool Engine {get;private set;}
    BindingSet? keys;
    Preferences? prefs;
    IntPtr target;
    int center,paused;
    bool managed,printOk=true,restoreQueued;
    CancellationTokenSource? pending;
    Forms.ToolStripMenuItem? delayed=null;
    bool Send(uint msg,int command=0)=>managed && target!=IntPtr.Zero &&
        SendMessageTimeoutW(target,msg,(IntPtr)command,IntPtr.Zero,0x22,500,out var result)!=IntPtr.Zero && result!=IntPtr.Zero;
    bool Applicable(int index)=>index==0 || (managed && (index!=1||center!=0) && (paused==0 || (index==3 && paused==1)));
    IEnumerable<int> Wanted(KeyProfile p)=>p.Keys.Where((key,i)=>Applicable(i));
    void SetupKeys(IntPtr h){
        Engine=true;
        Environment.SetEnvironmentVariable("PANEKITE_KEYS","2");
        Profile=KeyProfile.Read(profileFile,out var warning);
        keys=new BindingSet((id,key)=>RegisterHotKey(h,id,(uint)((key>>8)|0x4000),(uint)(key&255)),id=>UnregisterHotKey(h,id));
        HwndSource.FromHwnd(h)!.AddHook(KeyMessage);
        keys.Apply(Wanted(Profile),false);
        hot=keys.Has(Profile.Keys[0]);
        Status.Text=!hot?"复位快捷键不可用":
            warning.Length>0?warning:"";
    }
    void ShowPreferences(){
        if(prefs!=null){prefs.Activate();return;}
        var w=new Preferences(this); prefs=w; w.Closed+=(_,_)=>prefs=null;
        w.Show();
    }
    internal string StateOf(int i){
        if(!Engine)return "仅预览";
        if(Profile.Keys[i]==0)return "已关闭";
        if(i!=0 && target!=IntPtr.Zero && !managed)return "旧版后端";
        if(!Applicable(i))return target==IntPtr.Zero?"分屏后启用":paused!=0?"暂停中":"布局不支持";
        return keys!.Has(Profile.Keys[i])?"已启用":"不可用";
    }
    internal string ContextText()=>!Engine?"预览模式":
        target!=IntPtr.Zero&&!managed?"分屏组件不兼容":
        !printOk?"打印屏幕键仍由系统处理":
        "";
    internal string? SaveProfile(KeyProfile next,bool? login){
        if(!Engine || busy)return "当前不能修改设置。";
        if(next.Error() is string invalid)return invalid;
        RefreshTarget();
        if(target!=IntPtr.Zero && !managed)return "分屏组件不兼容";
        bool changed=managed && (next.PanelPrint!=Profile.PanelPrint || !printOk);
        try{
            int failed=keys!.Apply(Wanted(next),true,()=>{
                if(changed&&!Send(0x831a,next.PanelPrint?1:0))throw new IOException("分屏组件未确认 打印屏幕键 配置");
                if(login is bool value)LoginStart.Set(value);
                try{next.Save(profileFile);}
                catch{
                    if(login is bool attempted)LoginStart.Set(!attempted);
                    throw;
                }
            });
            if(failed!=0)return KeyProfile.Describe(failed)+" 已占用 · 未保存";
        }catch(Exception ex){
            if(changed)printOk=Send(0x831a,Profile.PanelPrint?1:0);
            return "未保存 · "+ex.Message;
        }
        Profile=next;hot=keys!.Has(Profile.Keys[0]);printOk=true;
        Status.Text="设置已保存 · "+KeyProfile.Describe(Profile.Keys[0])+" 复位";
        Draw();UpdateLock();return null;
    }
    void RefreshTarget(){
        if(!Engine)return;
        var h=FindWindowW("DeskSplitCompositorWindow",null);
        int c=h==IntPtr.Zero?0:GetPropW(h,"TripleScreenCenter").ToInt32();
        int p=h==IntPtr.Zero?0:GetPropW(h,"PaneKiteSuspended").ToInt32();
        bool m=h!=IntPtr.Zero && GetPropW(h,"PaneKiteKeys").ToInt32()==2;
        bool fresh=h!=target || managed!=m;
        if(!fresh && c==center && p==paused)return;
        center=c;paused=p;target=h;managed=m;
        if(fresh||paused!=0)pending?.Cancel();
        if(fresh)printOk=!managed||Send(0x831a,Profile.PanelPrint?1:0);
        int conflict=keys!.Apply(Wanted(Profile),false);
        hot=keys.Has(Profile.Keys[0]);
        if(conflict!=0)Status.Text=KeyProfile.Describe(conflict)+" 不可用";
    }
    void UpdateLock(){
        RefreshTarget();
        Lock.Text=!Engine?"布局预览":target==IntPtr.Zero?"未分屏":!managed?"旧版分屏组件":paused!=0?"分屏已暂停":
           center is 1 or 2 ? (center==1?"鼠标已锁中屏   ":"可自由跨屏   ")+(StateOf(1)=="已启用"?KeyProfile.Describe(Profile.Keys[1]):StateOf(1)):"分屏运行中";
    }
    async Task DelayCapture(){
        if(pending!=null){pending.Cancel();return;}
        RefreshTarget();
        if(!managed||paused!=0||busy){ShowPanel();Status.Text="截图不可用";return;}
        using var token=new CancellationTokenSource(); pending=token;
        if(delayed!=null)delayed.Text="取消延时截图";
        try{
            var start=target;
            for(int i=0;i<25;i++){
                await Task.Delay(200,token.Token);
                if(!NormalDesktop()||target!=start||busy)return;
            }
            if(!token.IsCancellationRequested && !Send(0x8319))Status.Text="截图失败";
        }catch(OperationCanceledException){}
        finally{pending=null;if(delayed!=null)delayed.Text="5 秒后截取实体屏到剪贴板";}
    }
    IntPtr KeyMessage(IntPtr h,int msg,IntPtr w,IntPtr l,ref bool handled){
        if(msg==0x2b1||msg==0x218)pending?.Cancel();
        if(msg!=0x312||keys==null)return IntPtr.Zero;
        int chord=keys.Lookup(w.ToInt32());
        if(chord==0)return IntPtr.Zero;
        handled=true;
        if(prefs?.Recording(chord)==true)return IntPtr.Zero;
        int i=Array.IndexOf(Profile.Keys,chord);
        if(i<0)return IntPtr.Zero;
        if(prefs?.Testing==true){prefs.Received(i);return IntPtr.Zero;}
        Dispatcher.InvokeAsync(async ()=>{
            if(i==0){await Restore();return;}
            RefreshTarget();if(busy || !Applicable(i))return;
            if(i==4){await DelayCapture();return;}
            bool ok=i==2?Send(0x8319):Send(0x831a,i==1?3:2);
            if(!ok)Status.Text="未执行 · "+KeyProfile.Names[i];
            UpdateLock();
        });
        return IntPtr.Zero;
    }
    internal void Diagnostics(Window owner){
        GetClipCursor(out var clip);
        string report="PaneKiteX "+typeof(Panel).Assembly.GetName().Version+" · Windows "+Environment.OSVersion.Version+
         "\n"+ContextText()+"\n"+Lock.Text+"\n"+string.Join("\n",Forms.Screen.AllScreens.Select((s,i)=>$"屏幕 {i+1}  {s.Bounds} {(s.Primary?"主屏":"")}"))+
         $"\n鼠标限制  ({clip.Left},{clip.Top}) 至 ({clip.Right},{clip.Bottom})\n"+
         string.Join("\n",KeyProfile.Names.Select((s,i)=>s+"   "+KeyProfile.Describe(Profile.Keys[i])+"   "+StateOf(i)))+
         "\n打印屏幕键  "+(Profile.PanelPrint?"分屏接管":"跟随系统")+"\n布局  "+names[index]+"\n"+PerformanceSample();
        var viewer=new Window{Owner=owner,Width=620,Height=510,Title="屏鸢 · 运行报告",WindowStartupLocation=WindowStartupLocation.CenterOwner,Background=Background};
        var root=new DockPanel{Margin=new Thickness(16)};
        var bar=new StackPanel{Orientation=Orientation.Horizontal};
        DockPanel.SetDock(bar,Dock.Bottom);root.Children.Add(bar);
        var save=new Button{Content="导出当前报告",Padding=new Thickness(10)};
        bar.Children.Add(save);
        save.Click+=(_,_)=>{
            var dialog=new Microsoft.Win32.SaveFileDialog{FileName="PaneKiteX-diagnostics.txt",Filter="文本文件|*.txt"};
            if(dialog.ShowDialog(viewer)==true)try{File.WriteAllText(dialog.FileName,report);}catch(IOException){MessageBox.Show(viewer,"写入失败");}catch(UnauthorizedAccessException){MessageBox.Show(viewer,"请改用可写目录");}
        };
        root.Children.Add(new TextBox{Text=report,IsReadOnly=true,TextWrapping=TextWrapping.Wrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Padding=new Thickness(12)});
        viewer.Content=root;viewer.ShowDialog();
    }
    static string PerformanceSample(){
        try{
            using var self=Process.GetCurrentProcess();
            var line=$"面板内存 {self.WorkingSet64/1048576} 兆字节 · 句柄 {self.HandleCount}";
            foreach(var p in Process.GetProcessesByName("dscomp"))using(p)
                line+=$"\n分屏进程内存 {p.WorkingSet64/1048576} 兆字节 · 句柄 {p.HandleCount} · 线程 {p.Threads.Count}";
            return line;
        }catch{return "性能数据暂不可用";}
    }
}
