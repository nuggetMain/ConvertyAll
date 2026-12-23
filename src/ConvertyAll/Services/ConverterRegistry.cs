using ConvertyAll.Engines;
namespace ConvertyAll.Services;
public sealed record ConversionPlan(IReadOnlyList<IConverterEngine> Engines,IReadOnlyList<string> Formats,string Description);
public sealed class ConverterRegistry {
 readonly List<IConverterEngine> engines=new();
 public ConverterRegistry(){engines.AddRange(new IConverterEngine[]{new ImageEngine(),new MediaEngine(true),new MediaEngine(false),new OfficeEngine(),new PandocEngine(),new ArchiveEngine(),new EbookEngine(),new FontEngine(),new SubtitleEngine()});}
 public IReadOnlyList<IConverterEngine> Engines=>engines;
 public ConversionPlan? FindPlan(string source,string target){
  var direct=engines.FirstOrDefault(e=>e.CanConvert(source,target));if(direct!=null)return new(new[]{direct},new[]{source,target},direct.Name);
  foreach(var first in engines)foreach(var mid in first.GetSupportedTargets(source)){var second=engines.FirstOrDefault(e=>e.CanConvert(mid,target));if(second!=null)return new(new[]{first,second},new[]{source,mid,target},$"{first.Name} → {mid} → {second.Name}");}
  return null;
 }
 public IReadOnlyCollection<string> Targets(string source)=>engines.SelectMany(e=>e.GetSupportedTargets(source)).Distinct(StringComparer.OrdinalIgnoreCase).Where(t=>FindPlan(source,t)!=null).Order().ToArray();
}