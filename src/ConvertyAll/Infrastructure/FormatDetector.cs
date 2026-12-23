namespace ConvertyAll.Infrastructure;
public static class FormatDetector {
 static readonly Dictionary<string,string> Ext=new(StringComparer.OrdinalIgnoreCase) {
 [".jpg"]="JPG",[".jpeg"]="JPG",[".png"]="PNG",[".gif"]="GIF",[".webp"]="WEBP",[".bmp"]="BMP",[".tif"]="TIFF",[".tiff"]="TIFF",[".pdf"]="PDF",[".docx"]="DOCX",[".doc"]="DOC",[".odt"]="ODT",[".rtf"]="RTF",[".txt"]="TXT",[".md"]="MD",[".html"]="HTML",[".htm"]="HTML",[".csv"]="CSV",[".json"]="JSON",[".xml"]="XML",[".yaml"]="YAML",[".yml"]="YAML",[".toml"]="TOML",[".mp4"]="MP4",[".mkv"]="MKV",[".mov"]="MOV",[".avi"]="AVI",[".webm"]="WEBM",[".mp3"]="MP3",[".wav"]="WAV",[".flac"]="FLAC",[".ogg"]="OGG",[".opus"]="OPUS",[".m4a"]="M4A",[".epub"]="EPUB",[".mobi"]="MOBI",[".azw3"]="AZW3",[".fb2"]="FB2",[".zip"]="ZIP",[".7z"]="7Z",[".tar"]="TAR",[".gz"]="GZ",[".srt"]="SRT",[".ass"]="ASS",[".ssa"]="SSA",[".vtt"]="VTT",[".ttf"]="TTF",[".otf"]="OTF",[".woff"]="WOFF",[".woff2"]="WOFF2",[".xlsx"]="XLSX",[".xls"]="XLS",[".pptx"]="PPTX",[".ppt"]="PPT",[".ods"]="ODS",[".odp"]="ODP",[".rst"]="RST",[".tex"]="TEX",[".org"]="ORG",[".adoc"]="ASCIIDOC",[".ini"]="INI",[".tsv"]="TSV",[".sqlite"]="SQLITE",[".db"]="SQLITE"
 };
 public static string Detect(string path) {
  try { using var f=File.OpenRead(path); Span<byte>b=stackalloc byte[16];var n=f.Read(b); if(n>=8&&b[..8].SequenceEqual(new byte[]{137,80,78,71,13,10,26,10}))return "PNG";
   if(n>=3&&b[0]==255&&b[1]==216&&b[2]==255)return "JPG";
   if(n>=6&&(System.Text.Encoding.ASCII.GetString(b[..6])=="GIF87a"||System.Text.Encoding.ASCII.GetString(b[..6])=="GIF89a"))return "GIF";
   if(n>=4&&System.Text.Encoding.ASCII.GetString(b[..4])=="%PDF")return "PDF";
   if(n>=4&&System.Text.Encoding.ASCII.GetString(b[..4])=="RIFF")return "RIFF";
   if(n>=4&&b[0]==0x50&&b[1]==0x4B&&b[2]==0x03&&b[3]==0x04)return Ext.GetValueOrDefault(Path.GetExtension(path).ToLowerInvariant(),"ZIP");
   if(n>=3&&System.Text.Encoding.ASCII.GetString(b[..3])=="ID3")return "MP3";
   if(n>=4&&System.Text.Encoding.ASCII.GetString(b[..4])=="fLaC")return "FLAC";
   if(n>=4&&System.Text.Encoding.ASCII.GetString(b[..4])=="OggS")return "OGG";
  }catch{}
  return Ext.GetValueOrDefault(Path.GetExtension(path),Path.GetExtension(path).TrimStart('.').ToUpperInvariant());
 }
}