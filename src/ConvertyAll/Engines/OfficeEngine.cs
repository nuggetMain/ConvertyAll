using ConvertyAll.Infrastructure;using ConvertyAll.Models;
namespace ConvertyAll.Engines;
public sealed class OfficeEngine:ExternalEngine {
 public override string Name=>"LibreOffice";
 static readonly string[] F={"DOCX","DOC","ODT","RTF","TXT","PDF","XLSX","XLS","ODS","PPTX","PPT","ODP"};
 public OfficeEngine():base(ProcessRunner.FindExecutable("soffice")??"soffice",F,F){}
 public override async Task ConvertAsync(ConversionJob j,IProgress<double>? p,CancellationToken ct){var dir=Path.GetDirectoryName(j.OutputPath)!;var ext=j.TargetFormat.ToLowerInvariant();var t=TempFor(j);try{await Run(Executable,new[]{"--headless","--convert-to",ext,"--outdir",dir,j.SourcePath},p,ct);var made=Path.Combine(dir,Path.GetFileNameWithoutExtension(j.SourcePath)+"."+ext);if(!File.Exists(made))throw new IOException("LibreOffice не создал ожидаемый файл.");if(File.Exists(j.OutputPath))File.Delete(j.OutputPath);File.Move(made,j.OutputPath);}finally{if(File.Exists(t))File.Delete(t);}}
}