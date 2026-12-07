using System;
using System.IO;
using System.Linq;
using System.Reflection;

internal static class Program
{
    private static int Main(string[] args)
    {
        string game=Path.GetFullPath(args[0]),mod=Path.GetFullPath(args[1]);
        AppDomain.CurrentDomain.AssemblyResolve+=(sender,e)=>
        {
            string name=new AssemblyName(e.Name).Name;
            string path=name=="SCIEPort"?mod:Path.Combine(game,name=="Survivalcraft"?"Survivalcraft.exe":name+".dll");
            return File.Exists(path)?Assembly.LoadFrom(path):null;
        };
        try {
            if(args.Length>3&&args[2]=="--blueprint") { BlueprintTests.ValidateBlueprintFile(args[3]);return 0; }
            if(args.Length>5&&args[2]=="--blueprint-assembly") { BlueprintTests.ValidateBlueprintFile(args[3],args.Skip(4).ToArray());return 0; }
            BlueprintTests.Run();if(args.Length>2&&args[2]=="--live")BlueprintTests.Live();return 0;
        } catch(Exception ex) { Console.Error.WriteLine(ex);return 1; }
    }
}
