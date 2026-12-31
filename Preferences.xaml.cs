using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Diagnostics;
using Microsoft.Win32;
using Forms=System.Windows.Forms;

namespace PaneKiteX;
public partial class Preferences:Window
{
    readonly Panel panel;
    readonly int[] draft;
    bool startup;
    readonly Button[] editors=new Button[5];
    readonly Button[] clears=new Button[5];
    readonly TextBlock[] flags=new TextBlock[5];
    readonly DispatcherTimer timer=new(){Interval=TimeSpan.FromSeconds(1)};
    int editing=-1;
    DateTime testUntil;
    internal bool Testing=>DateTime.UtcNow<testUntil;
    internal Preferences(Panel owner){
        InitializeComponent();
        Owner=panel=owner;Icon=owner.Icon;
        draft=(int[])panel.Profile.Keys.Clone();
        OverridePrint.IsChecked=panel.Profile.PanelPrint;Physical.IsChecked=panel.Profile.Physical;
        Virtual.IsChecked=!panel.Profile.Physical;SystemPrint.IsChecked=!panel.Profile.PanelPrint;
        LockOnSplit.IsChecked=panel.Profile.LockOnSplit;FreeMouse.IsChecked=!panel.Profile.LockOnSplit;
        try{startup=panel.Engine && LoginStart.Enabled();}
        catch{Message.Text="无法读取开机启动项";Startup.IsEnabled=NoStartup.IsEnabled=false;}
        Startup.IsChecked=startup;NoStartup.IsChecked=!startup;
        foreach(var option in new[]{Startup,NoStartup,FreeMouse,LockOnSplit,Physical,Virtual,SystemPrint,OverridePrint})
            option.Checked+=(_,_)=>{StopTest();Message.Text="";};
        for(int i=0;i<draft.Length;i++){
            int j=i;
            var row=new DockPanel();
            var name=KeyProfile.Names[i];
            row.Children.Add(new TextBlock{Text=name,Width=174,VerticalAlignment=VerticalAlignment.Center});
            Button Add(string label,double width,Action click){
                var b=new Button{Content=label,Width=width};
                AutomationProperties.SetName(b,name+" "+label);
                b.Click+=(_,_)=>click();row.Children.Add(b);return b;
            }
            editors[i]=Add("录制",236,()=>{StopTest();Message.Text="";editing=j;Paint();});
            editors[i].LostKeyboardFocus+=(_,_)=>{if(editing==j){editing=-1;Paint();}};
            clears[i]=Add("取消绑定",98,()=>{draft[j]=0;editing=-1;Message.Text="";Paint();});
            clears[i].Focusable=false;
            flags[i]=new TextBlock{Margin=new Thickness(9,0,0,0),VerticalAlignment=VerticalAlignment.Center,Foreground=Brushes.LightBlue};
            row.Children.Add(flags[i]); Rows.Children.Add(row);
        }
        ResetAll.Click+=(_,_)=>{StopTest();KeyProfile.Default.Keys.CopyTo(draft,0);editing=-1;Message.Text="";Paint();};
        Test.Click+=(_,_)=>{
            if(Testing){StopTest();return;}
            if(Startup.IsChecked!=startup || LockOnSplit.IsChecked!=panel.Profile.LockOnSplit || !draft.SequenceEqual(panel.Profile.Keys) || OverridePrint.IsChecked!=panel.Profile.PanelPrint || Physical.IsChecked!=panel.Profile.Physical){Message.Text="有未保存的更改";return;}
            testUntil=DateTime.UtcNow.AddSeconds(12);
            Message.Text="测试中";
            Paint();
        };
        Save.Click+=(_,_)=>{
            StopTest();
            var p=new KeyProfile(1,(int[])draft.Clone(),OverridePrint.IsChecked==true,Physical.IsChecked==true,LockOnSplit.IsChecked==true);
            bool enabled=Startup.IsChecked==true;
            var error=panel.SaveProfile(p,enabled==startup?null:enabled);
            if(error==null)startup=enabled;
            Message.Text=error??"已保存";
            Paint();
        };
        Cancel.Click+=(_,_)=>Close();
        Coffee.Click+=(_,_)=>{
            StopTest();
            new Sponsor{Owner=this,Icon=Icon}.ShowDialog();
        };
        PreviewKeyDown+=Record;
        timer.Tick+=(_,_)=>Paint();
        Closed+=(_,_)=>timer.Stop();
        Deactivated+=(_,_)=>{editing=-1;StopTest();};
        Save.IsEnabled=Test.IsEnabled=panel.Engine;
        timer.Start();Paint();
    }
    void StopTest(){testUntil=DateTime.MinValue;Test.Content="测试快捷键";}
    internal void Received(int i){
        Message.Text="已收到 · "+KeyProfile.Names[i];
        StopTest();
    }
    internal bool Recording(int chord){
        if(editing<0)return false;
        draft[editing]=chord;editing=-1;Paint();return true;
    }
    void Record(object sender,KeyEventArgs e){
        if(editing<0 || e.Key==Key.Tab)return;
        e.Handled=true;
        var key=e.Key==Key.System?e.SystemKey:e.Key;
        if(key==Key.Escape){editing=-1;Paint();return;}
        if(key==Key.Back){if(editing!=0)Recording(0);else Message.Text="恢复单屏快捷键不能为空";return;}
        if(key is Key.LeftAlt or Key.RightAlt or Key.LeftShift or Key.RightShift or Key.LeftCtrl or Key.RightCtrl)return;
        int chord=((int)Keyboard.Modifiers<<8)|KeyInterop.VirtualKeyFromKey(key);
        if(!KeyProfile.Allowed(chord)){Message.Text="不支持此组合键";return;}
        Recording(chord);Message.Text="";
    }
    static string SystemPreference(){
        try{
            using var key=Registry.CurrentUser.OpenSubKey(@"Control Panel\Keyboard");
            return key?.GetValue("PrintScreenKeyForSnippingEnabled") switch{
                1=>"打开截图工具",
                0=>"跟随系统",
                _=>"跟随系统"
            };
        }catch{return "跟随系统";}
    }
    void Paint(){
        SystemPrint.Content=SystemPreference();
        Scope.Text=panel.ContextText();Scope.Visibility=Scope.Text.Length==0?Visibility.Collapsed:Visibility.Visible;
        Test.Content=Testing?$"等待按键 · {Math.Ceiling((testUntil-DateTime.UtcNow).TotalSeconds)} 秒":"测试快捷键";
        for(int i=0;i<draft.Length;i++){
            editors[i].Content=editing==i?"等待按键…":KeyProfile.Describe(draft[i]);
            bool clear=i!=0 && editing==i && draft[i]!=0;
            clears[i].Visibility=clear?Visibility.Visible:Visibility.Collapsed;
            string state=panel.StateOf(i);
            flags[i].Text=editing==i?"":draft[i]!=panel.Profile.Keys[i]?"待保存":
                state is "不可用" or "布局不支持" or "旧版后端"?state:"";
        }
    }
}
