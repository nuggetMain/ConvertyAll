using ConvertyAll.Infrastructure;using ConvertyAll.Models;
namespace ConvertyAll.Engines;
public sealed class EbookEngine:ExternalEngine {
 public override string Name=>"Calibre";
 static readonly string[] F={"EPUB","MOBI","AZW3","FB2","PDF","TXT","HTML"};
 public EbookEngine():base(ProcessRunner.FindExecutable("ebook-convert")??"ebook-convert",F,F){}
 public override async Task ConvertAsync(ConversionJob j,IProgress<double>? p,CancellationToken ct){var t=TempFor(j);try{await Run(Executable,new[]{j.SourcePath,t},p,ct);Commit(t,j.OutputPath);}finally{if(File.Exists(t))File.Delete(t);}}
}