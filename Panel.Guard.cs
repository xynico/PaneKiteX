#if ENGINE
using System;
using System.IO;
using System.Threading;
using System.Diagnostics;
using System.Windows.Threading;
using DesktopSplitter.Interop;

namespace PaneKiteX;
public partial class Panel {
    Process? guard;
    EventWaitHandle? pulse,stop,running,failed;
    readonly DispatcherTimer heartbeat=new(){Interval=TimeSpan.FromSeconds(1)};
    void InitGuard(){
        heartbeat.Tick+=(_,_)=>{
            if(guard==null)return;
            if(failed?.WaitOne(0)==true || guard.HasExited){
                bool fault=failed?.WaitOne(0)==true;
                if(fault&&!guard.HasExited){Apply.IsEnabled=false;Status.Text="正在恢复单屏…";return;}
                StopGuard();
                Status.Text=fault?"异常恢复完成":"恢复进程已退出";
                if(!busy)_=Restore();
                return;
            }
            pulse?.Set();
            if(busy){running?.Reset();return;}
            RefreshTarget();if(target!=IntPtr.Zero)running?.Set();
            else if(running?.WaitOne(0)==false)StopGuard();
        };
        heartbeat.Start();
    }
    void ArmGuard(){
        if(guard!=null && !guard.HasExited){running?.Reset();return;}
        StopGuard();
        string exe=Path.Combine(AppContext.BaseDirectory,"PaneKiteGuard.exe");
        string id=Guid.NewGuid().ToString("N");
        string name=@"Local\PaneKiteX."+id;
        using var readySignal=new EventWaitHandle(false,EventResetMode.ManualReset,name+".ready");
        pulse=new(false,EventResetMode.AutoReset,name+".pulse");
        stop=new(false,EventResetMode.ManualReset,name+".stop");
        running=new(false,EventResetMode.ManualReset,name+".running");
        failed=new(false,EventResetMode.ManualReset,name+".failed");
        try{
            guard=Process.Start(new ProcessStartInfo(exe,$"{Environment.ProcessId} {id}"){UseShellExecute=false,CreateNoWindow=true});
            if(guard==null||!readySignal.WaitOne(4000))throw new InvalidOperationException("恢复进程启动失败");
        }catch{StopGuard();throw;}
    }
    void StopGuard(){
        stop?.Set();stop?.Dispose();pulse?.Dispose();running?.Dispose();failed?.Dispose();guard?.Dispose();
        guard=null;stop=pulse=running=failed=null;
    }
}
#endif
