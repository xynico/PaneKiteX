using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Input;

namespace PaneKiteX;

internal sealed record KeyProfile(int Version, int[] Keys, bool PanelPrint, bool Physical, bool LockOnSplit=false)
{
    public static readonly string[] Names={"恢复单屏","锁定或解锁中屏鼠标","立即截取实体屏","暂停或继续分屏","5 秒后截取实体屏"};
    public static KeyProfile Default => new(1,new[]{0x377,0x378,0x32c,0x753,0},false,true);
    public static string Describe(int chord){
        if(chord==0)return "未绑定";
        int vk=chord&255;
        var key=KeyInterop.KeyFromVirtualKey(vk);
        string label=vk==44?"打印屏幕键":vk>=48&&vk<=57?((char)vk).ToString():vk>=96&&vk<=105?"小键盘 "+(vk-96):key.ToString();
        return ((chord&512)!=0?"Ctrl + ":"")+((chord&256)!=0?"Alt + ":"")+((chord&1024)!=0?"Shift + ":"")+label;
    }
    public static bool Allowed(int chord){
        int code=chord&255, mod=chord>>8;
        if(mod<1||mod>7||chord is 0x109 or 0x173 or 0x31b or 0x61b or 0x32e or 0x12c or 0x141)return false;
        // Reserve editing shortcuts and single-modifier text input.
        if((code>=48 && code<=57)||(code>=65 && code<=90))
            return mod is 3 or 5 or 6 or 7;
        return code is >=112 and <=122 or >=124 and <=135 or >=96 and <=105 or 44;
    }
    public string? Error(){
        if(Version!=1||Keys==null||Keys.Length!=Names.Length)return "不支持的配置版本";
        if(Keys[0]==0)return "恢复单屏快捷键不能为空";
        if(LockOnSplit && Keys[1]==0)return "请先设置鼠标解锁快捷键";
        if(Keys.Any(k=>k!=0&&!Allowed(k)))return "不支持此组合键";
        if(Keys.Where(k=>k!=0).GroupBy(k=>k).Any(g=>g.Count()>1))return "快捷键重复";
        return null;
    }
    public static KeyProfile Read(string file,out string warning){
        warning="";
        foreach(string path in new[]{file,file+".bak"}){
            if(!File.Exists(path))continue;
            try {
                if(new FileInfo(path).Length>16384)throw new InvalidDataException();
                var p=JsonSerializer.Deserialize<KeyProfile>(File.ReadAllText(path));
                if(p!=null && p.Error()==null){
                    if(path!=file)warning="配置异常，已加载上次备份";
                    return p;
                }
            }catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or JsonException){}
            warning="配置不可用，已使用默认值";
        }
        return Default;
    }
    public void Save(string path){
        if(Error() is string reason)throw new InvalidDataException(reason);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{
            File.WriteAllText(temp,JsonSerializer.Serialize(this));
            if(File.Exists(path))File.Replace(temp,path,path+".bak");
            else File.Move(temp,path);
        }finally{if(File.Exists(temp))File.Delete(temp);}
    }
}

// Registrations are keyed by chord, not action. A swap never releases either chord.
internal sealed class BindingSet
{
    readonly Func<int,int,bool> acquire;
    readonly Action<int> release;
    readonly Dictionary<int,int> ids=new();
    int serial=1100;
    public BindingSet(Func<int,int,bool> add,Action<int> remove){acquire=add;release=remove;}
    public bool Has(int key)=>ids.ContainsKey(key);
    public int Lookup(int id)=>ids.FirstOrDefault(kv=>kv.Value==id).Key;
    public int Apply(IEnumerable<int> input,bool strict,Action? commit=null){
        var wanted=input.Where(k=>k!=0).ToHashSet();
        var fresh=new List<int>();
        int conflict=0;
        void Drop(int key){release(ids[key]);ids.Remove(key);}
        try{
            foreach(var key in wanted){
                if(Has(key))continue;
                do {if(++serial>0xbffe)serial=1101;}while(ids.ContainsValue(serial));
                if(!acquire(serial,key)){
                    conflict=key;
                    if(strict){foreach(int k in fresh)Drop(k);return key;}
                    continue;
                }
                ids.Add(key,serial);fresh.Add(key);
            }
            commit?.Invoke();
        }catch{foreach(int k in fresh)Drop(k);throw;}
        foreach(int key in ids.Keys.Except(wanted).ToArray())Drop(key);
        return conflict;
    }
    internal static void SelfTest(){
        var held=new HashSet<int>();
        var b=new BindingSet((id,key)=>key!=0x371&&held.Add(id),id=>held.Remove(id));
        void Check(bool value){if(!value)throw new InvalidDataException("快捷键自检失败");}
        var p=KeyProfile.Default;
        Check(!p.LockOnSplit && (p with {LockOnSplit=true,Keys=new[]{0x377,0,0,0,0}}).Error()!=null);
        Check(p.Error()==null && !p.PanelPrint && !KeyProfile.Allowed(0x37b) && !KeyProfile.Allowed(0x841));
        Check((p with {Keys=new[]{0x377,0x377,0,0,0}}).Error()!=null);
        Check(b.Apply(p.Keys,true)==0 && held.Count==4);
        var initial=held.ToArray();
        Check(b.Apply(p.Keys.Reverse(),true)==0 && held.SetEquals(initial));
        Check(b.Apply(new[]{0x370,0x371},true)==0x371 && held.SetEquals(initial));
        try{b.Apply(new[]{0x370},true,()=>throw new IOException());}catch(IOException){}
        Check(held.SetEquals(initial));b.Apply(Array.Empty<int>(),false);Check(held.Count==0);
        string path=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".json");
        try{
            File.WriteAllText(path,"{\"Version\":1,\"Keys\":[887,888,812,1875,0],\"PanelPrint\":false,\"Physical\":true}");
            Check(!KeyProfile.Read(path,out var oldWarning).LockOnSplit && oldWarning=="");
            (p with{PanelPrint=true,LockOnSplit=true}).Save(path);
            Check(KeyProfile.Read(path,out _).LockOnSplit);
            Check(KeyProfile.Read(path,out _).PanelPrint);
            File.WriteAllText(path,"{");Check(!KeyProfile.Read(path,out var warn).PanelPrint && warn.Length>0);
        }finally{File.Delete(path);File.Delete(path+".bak");}
    }
}
