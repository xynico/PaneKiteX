using System;
using System.Threading;
using System.Diagnostics;
using System.IO;
using DesktopSplitter.Services;
using DesktopSplitter.Interop;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;

static class Program {
    static int Main(string[] args){
        if(args.Length!=2 || !int.TryParse(args[0],out int pid)|| !Guid.TryParseExact(args[1],"N",out _))return 2;
        try{
            using var parent=Process.GetProcessById(pid);
            if(!string.Equals(parent.MainModule?.FileName,Path.Combine(AppContext.BaseDirectory,"PaneKiteX.exe"),StringComparison.OrdinalIgnoreCase))return 3;
            AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(AppContext.BaseDirectory,"DesktopSplitter.dll"));
            return Watch(parent,@"Local\PaneKiteX."+args[1]);
        }catch{return 4;}
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Watch(Process parent,string name){
        using var ready=EventWaitHandle.OpenExisting(name+".ready");
        using var pulse=EventWaitHandle.OpenExisting(name+".pulse");
        using var stop=EventWaitHandle.OpenExisting(name+".stop");
        using var running=EventWaitHandle.OpenExisting(name+".running");
        using var fail=EventWaitHandle.OpenExisting(name+".failed");
        ready.Set();
        int missed=0,absent=0;
        while(true){
            int i=WaitHandle.WaitAny(new[]{stop,pulse},1000);
            if(i==0)return 0;
            missed=i==1?0:missed+1;
            bool missing=running.WaitOne(0)&&!CompositorLauncher.IsRunning();
            absent=missing?absent+1:0;
            if(parent.HasExited||missed>=30||absent>=6){
                if(stop.WaitOne(500))return 0;
                fail.Set();
                for(int attempt=0;attempt<2;attempt++){
                    try{
                        if(DisplayConfig.EnumerateVirtual().Count>0 || CompositorLauncher.IsRunning())
                            ApplyService.Revert(new Progress<string>(_=>{}),CancellationToken.None);
                        if(DisplayConfig.EnumerateVirtual().Count==0)return 0;
                    }catch{ }
                    Thread.Sleep(1500);
                }
                return 5;
            }
        }
    }
}
