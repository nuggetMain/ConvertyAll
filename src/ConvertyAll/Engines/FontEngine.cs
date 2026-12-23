using ConvertyAll.Infrastructure;using ConvertyAll.Models;
namespace ConvertyAll.Engines;
public sealed class FontEngine:ExternalEngine {
 public override string Name=>"FontTools (ttx)";
 public FontEngine():base(ProcessRunner.FindExecutable("fonttools")??"fonttools",new[]{"TTF","OTF","WOFF","WOFF2"},new[]{"TTF","OTF","WOFF","WOFF2"}){}
 public override async Task ConvertAsync(ConversionJob j,IProgress<double>? p,CancellationToken ct){var t=TempFor(j);try{var ext=j.TargetFormat.ToLowerInvariant();await Run(Executable,new[]{"ttx","-o",t,j.SourcePath},p,ct);if(!File.Exists(t))throw new IOException("FontTools не сформировал выходной файл: для бинарного формата требуется поддерживаемый fontTools subcommand.");Commit(t,j.OutputPath);}finally{if(File.Exists(t))File.Delete(t);}}
}