using ConvertyAll.Models;
namespace ConvertyAll.Engines;
public interface IConverterEngine {
 string Name {get;}
 bool CanConvert(string sourceFormat,string targetFormat);
 IReadOnlyCollection<string> GetSupportedTargets(string sourceFormat);
 Task ConvertAsync(ConversionJob job,IProgress<double>? progress,CancellationToken cancellationToken);
}