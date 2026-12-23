using ConvertyAll.Infrastructure;using ConvertyAll.Models;
namespace ConvertyAll.Engines;
public sealed class MediaEngine:ExternalEngine {
 readonly bool video; public override string Name=>video?"FFmpeg Video":"FFmpeg Audio";
 static readonly string[] V={"MP4","MKV","WEBM","MOV","AVI","WMV","FLV","MPEG","MPG","TS","M2TS","3GP","OGV","GIF","APNG"};
 static readonly string[] A={"MP3","FLAC","WAV","AIFF","ALAC","AAC","M4A","OGG","OPUS","WMA","AC3","DTS","AMR","APE","WV"};
 public MediaEngine(bool isVideo):base(ProcessRunner.FindExecutable("ffmpeg")??"ffmpeg",isVideo?V:A,isVideo?V:A){video=isVideo;}
 public override async Task ConvertAsync(ConversionJob j,IProgress<double>? p,CancellationToken ct){var t=TempFor(j);try{await Run(Executable,new[]{"-y","-i",j.SourcePath,"-map_metadata", "0",t},p,ct);Commit(t,j.OutputPath);}finally{if(File.Exists(t))File.Delete(t);}}
}