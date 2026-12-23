using ConvertyAll.Infrastructure; using ConvertyAll.Models;
namespace ConvertyAll.Engines;
public abstract class ExternalEngine : IConverterEngine {
 protected readonly string Executable; protected readonly HashSet<string> Sources; protected readonly HashSet<string> Targets;
 public abstract string Name {get;}
 protected ExternalEngine(string executable,IEnumerable<string> sources,IEnumerable<string> targets){Executable=executable;Sources=new(sources,StringComparer.OrdinalIgnoreCase);Targets=new(targets,StringComparer.OrdinalIgnoreCase);}
 public virtual bool CanConvert(string s,string t)=>Sources.Contains(s)&&Targets.Contains(t)&&!s.Equals(t,StringComparison.OrdinalIgnoreCase);
 public virtual IReadOnlyCollection<string> GetSupportedTargets(string s)=>Sources.Contains(s)?Targets.Where(t=>!t.Equals(s,StringComparison.OrdinalIgnoreCase)).ToArray():Array.Empty<string>();
 public abstract Task ConvertAsync(ConversionJob job,IProgress<double>? progress,CancellationToken cancellationToken);
 protected async Task Run(string exe,IEnumerable<string> args,IProgress<double>? progress,CancellationToken ct) {
  AppLogger.Info($"Движок {Name}: подготовка запуска {exe}.");
  var r=await ProcessRunner.RunAsync(exe,args,progress,ct);
  if(r.ExitCode!=0) throw new InvalidOperationException($"{Name}: код {r.ExitCode}\n{r.StdErr}\n{r.StdOut}");
 }
 protected static string TempFor(ConversionJob j)=>Path.Combine(Path.GetDirectoryName(j.OutputPath)!,Path.GetFileNameWithoutExtension(j.OutputPath)+".partial"+Path.GetExtension(j.OutputPath));
 protected static void Commit(string temp,string output){if(!File.Exists(temp))throw new FileNotFoundException("Движок не создал выходной файл.",temp);if(File.Exists(output))File.Delete(output);File.Move(temp,output);}
}