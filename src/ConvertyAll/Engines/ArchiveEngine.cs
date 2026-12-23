using ConvertyAll.Infrastructure;using ConvertyAll.Models;
namespace ConvertyAll.Engines;
public sealed class ArchiveEngine:ExternalEngine {
 public override string Name=>"7-Zip";
 static readonly string[] F={"ZIP","7Z","TAR","GZ","BZ2","XZ","ZST"};
 public ArchiveEngine():base(ProcessRunner.FindExecutable("7z")??"7z",F,F){}
 public override async Task ConvertAsync(ConversionJob j,IProgress<double>? p,CancellationToken ct){var t=TempFor(j);try{await Run(Executable,new[]{"a","-t"+j.TargetFormat.ToLowerInvariant(),t,j.SourcePath},p,ct);Commit(t,j.OutputPath);}finally{if(File.Exists(t))File.Delete(t);}}
}