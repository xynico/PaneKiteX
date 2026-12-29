Add-Type -AssemblyName System.Drawing
$pngs=@()
foreach($n in 16,24,32,48,64,128,256){
 $bmp=[Drawing.Bitmap]::new(512,512)
 $g=[Drawing.Graphics]::FromImage($bmp)
 $g.SmoothingMode='AntiAlias'
 function Paint-Shape($hex,$points){
  $p=[Drawing.Point[]]@(for($i=0;$i -lt $points.Count;$i+=2){[Drawing.Point]::new($points[$i],$points[$i+1])})
  $b=[Drawing.SolidBrush]::new([Drawing.ColorTranslator]::FromHtml("#$hex"))
  $g.FillPolygon($b,$p);$b.Dispose()
 }
 $path=[Drawing.Drawing2D.GraphicsPath]::new()
 $path.AddArc(0,0,200,200,180,90);$path.AddArc(312,0,200,200,270,90);$path.AddArc(312,312,200,200,0,90);$path.AddArc(0,312,200,200,90,90)
 $path.CloseFigure()
 $g.FillPath([Drawing.SolidBrush]::new([Drawing.ColorTranslator]::FromHtml('#101D35')),$path)
 Paint-Shape '48E3CB' @(48,110,125,137,125,371,48,398)
 Paint-Shape '48E3CB' @(464,110,387,137,387,371,464,398)
 Paint-Shape 'F5FBFF' @(152,141,360,141,360,367,152,367)
 Paint-Shape '101D35' @(181,271,332,175,281,332,245,282)
 Paint-Shape '138A96' @(245,282,332,175,226,293)
 $small=[Drawing.Bitmap]::new($bmp,$n,$n)
 $ms=[IO.MemoryStream]::new();$small.Save($ms,[Drawing.Imaging.ImageFormat]::Png)
 $pngs+=,($ms.ToArray());$g.Dispose();$bmp.Dispose();$small.Dispose()
}
[IO.File]::WriteAllBytes("$PWD\icon.png",$pngs[-1])
$bw=[IO.BinaryWriter]::new([IO.File]::Create("$PWD\PaneKiteX.ico"))
$bw.Write([byte[]]@(0,0,1,0,7,0));$offset=118;$i=0
foreach($n in 16,24,32,48,64,128,0){
 $bw.Write([byte[]]@($n,$n,0,0,1,0,32,0));$bw.Write([int]$pngs[$i].Length);$bw.Write([int]$offset);$offset+=$pngs[$i++].Length
}
foreach($p in $pngs){$bw.Write($p)};$bw.Close()
