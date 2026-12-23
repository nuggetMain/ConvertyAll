using ConvertyAll.Models;
namespace ConvertyAll.Engines;
public sealed class SubtitleEngine:IConverterEngine {
 public string Name=>"Встроенный конвертер субтитров";
 static readonly HashSet<string> F=new(new[]{"SRT","ASS","SSA","VTT","SBV","LRC"},StringComparer.OrdinalIgnoreCase);
 public bool CanConvert(string s,string t)=>F.Contains(s)&&F.Contains(t)&&s!=t;
 public IReadOnlyCollection<string> GetSupportedTargets(string s)=>F.Contains(s)?F.Where(x=>x!=s).ToArray():Array.Empty<string>();
 public async Task ConvertAsync(ConversionJob j,IProgress<double>? progress,CancellationToken ct){
  var lines=await File.ReadAllLinesAsync(j.SourcePath,ct);var s=j.DetectedFormat??Path.GetExtension(j.SourcePath).Trim('.').ToUpperInvariant();var t=j.TargetFormat.ToUpperInvariant();
  string[] output;
  if(s=="SRT"&&t=="VTT"){output=new[]{"WEBVTT",""}.Concat(lines.Select(x=>x.Replace(',','.'))).ToArray();}
  else if(s=="VTT"&&t=="SRT"){output=lines.Where(x=>x!="WEBVTT").Select(x=>x.Replace('.',',')).ToArray();}
  else if(s=="SRT"&&t=="SBV"){var result=new List<string>();for(int i=0;i<lines.Length;i++){var line=lines[i];if(line.Contains("-->"))result.Add(line.Replace(" --> ",","));else if(!int.TryParse(line,out _))result.Add(line);}output=result.ToArray();}
  else if(s==t)output=lines; else throw new NotSupportedException($"Встроенное преобразование {s} → {t} не реализовано без потери семантики.");
  await File.WriteAllLinesAsync(j.OutputPath,output,ct);progress?.Report(1);
 }
}