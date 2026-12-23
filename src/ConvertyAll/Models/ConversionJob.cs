namespace ConvertyAll.Models;
public sealed class ConversionJob {
 public required string SourcePath {get;init;} public required string TargetFormat {get;init;}
 public required string OutputPath {get;init;} public string? DetectedFormat {get;set;}
 public string? EngineName {get;set;} public string? Log {get;set;}
}
public sealed record ConversionResult(bool Success,string OutputPath,string? Error=null,string? Log=null);
public sealed class AppSettings {
 public Dictionary<string,string> EnginePaths {get;set;} = new();
 public string OutputDirectory {get;set;} = "";
 public bool OutputBesideSource {get;set;} = true;
 public int ImageQuality {get;set;} = 92;
 public bool PreserveMetadata {get;set;} = true;
 public string ConflictPolicy {get;set;} = "Suffix";
 public bool StartWithWindows { get; set; } = false;
 public bool StartInTray { get; set; } = false;
 public bool MinimizeToTrayOnClose { get; set; } = true;
}