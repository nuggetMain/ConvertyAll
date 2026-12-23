using ConvertyAll.Infrastructure;using ConvertyAll.Models;
namespace ConvertyAll.Engines;
public sealed class ImageEngine:ExternalEngine {
 public override string Name=>"ImageMagick";
 static readonly string[] F={"PNG","JPG","JPEG","WEBP","AVIF","JXL","TIFF","BMP","GIF","ICO","TGA","DDS","PSD","SVG","EPS","PDF","HEIC","HEIF","EXR","HDR"};
 public ImageEngine():base(ProcessRunner.FindExecutable("magick")??"magick",F,F){}
 public override async Task ConvertAsync(ConversionJob j,IProgress<double>? p,CancellationToken ct){var t=TempFor(j);try{await Run(Executable,new[]{"-define","heic:speed=5",j.SourcePath,t},p,ct);Commit(t,j.OutputPath);}finally{if(File.Exists(t))File.Delete(t);}}
}