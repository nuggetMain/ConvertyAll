using ConvertyAll.Infrastructure;using ConvertyAll.Models;
namespace ConvertyAll.Engines;
public sealed class PandocEngine:ExternalEngine {
 public override string Name=>"Pandoc";
 static readonly string[] F={"MD","HTML","RST","TEX","ORG","ASCIIDOC","DOCX","ODT","RTF","EPUB","FB2","TXT"};
 public PandocEngine():base(ProcessRunner.FindExecutable("pandoc")??"pandoc",F,F){}
 static string PandocFormat(string f)=>f.ToLowerInvariant() switch{"asciidoc"=>"asciidoc","fb2"=>"fb2",_=>f.ToLowerInvariant()};
 public override async Task ConvertAsync(ConversionJob j,IProgress<double>? p,CancellationToken ct){var t=TempFor(j);try{await Run(Executable,new[]{"-f",PandocFormat(j.DetectedFormat??Path.GetExtension(j.SourcePath).Trim('.')),"-t",PandocFormat(j.TargetFormat),"-o",t,j.SourcePath},p,ct);Commit(t,j.OutputPath);}finally{if(File.Exists(t))File.Delete(t);}}
}