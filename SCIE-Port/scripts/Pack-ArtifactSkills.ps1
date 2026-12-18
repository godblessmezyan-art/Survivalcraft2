# Pack the built-in image_gen sheet. Preserve RGBA and leave a two-pixel gutter for bilinear sampling.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$root = Split-Path $PSScriptRoot
$source = [Drawing.Bitmap]::FromFile((Join-Path $root 'docs/assets/artifact-skills/original.png'))
$atlas = [Drawing.Bitmap]::new(512, 768)
$g = [Drawing.Graphics]::FromImage($atlas)
try {
    if ($source.Width -ne 1024 -or $source.Height -ne 1536) { throw 'Unexpected source grid' }
    $g.InterpolationMode = [Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $g.PixelOffsetMode = [Drawing.Drawing2D.PixelOffsetMode]::Half
    for ($i = 0; $i -lt 23; $i++) {
        $x = $i % 4
        $y = [int][Math]::Floor($i / 4)
        $cell = [Drawing.Rectangle]::new((128*$x+2), (128*$y+2), 124, 124)
        $g.DrawImage($source, $cell, (256*$x+11), (256*$y+22), 234, 234, [Drawing.GraphicsUnit]::Pixel)
    }
    $atlas.Save((Join-Path $root 'src/SCIEPort/Assets/Textures/ArtifactSkills.png'), [Drawing.Imaging.ImageFormat]::Png)
} finally {
    $g.Dispose()
    $atlas.Dispose()
    $source.Dispose()
}
