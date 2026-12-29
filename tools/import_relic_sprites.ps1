param([string]$Source = '', [string]$Root = (Split-Path -Parent $PSScriptRoot))
$ErrorActionPreference = 'Stop'
if (!$Source) { $Source = Join-Path $Root 'Art/Source/RelicCatalog001-128.png' }
$entries = @(Import-Csv -LiteralPath (Join-Path $Root 'Documentation/relic-art-order.tsv') -Delimiter "`t" -Encoding utf8)
if ($entries.Count -ne 128) { throw 'Expected 128 numbered artwork entries.' }
$outputDir = Join-Path $Root 'MythicRelicsTerraria/Assets/Relics'
$previewDir = Join-Path $Root 'Art'
New-Item -ItemType Directory -Path $outputDir, $previewDir -Force | Out-Null
Add-Type -AssemblyName System.Drawing
$drawingReferences = @([System.Drawing.Bitmap].Assembly.Location, [System.Drawing.Color].Assembly.Location, 'System.Runtime', 'System.Collections')
$drawingReferences += @([System.Drawing.Bitmap].Assembly.GetReferencedAssemblies() | Where-Object Name -Like 'System.Private.Windows*' | ForEach-Object { [Reflection.Assembly]::Load($_).Location })
Add-Type -ReferencedAssemblies $drawingReferences -TypeDefinition @'
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

public static class RelicSpriteImporter {
    public sealed class Result {
        public int Number { get; set; }
        public string Key { get; set; }
        public int[] SourceBounds { get; set; }
        public int OpaquePixels { get; set; }
    }
    public static Result[] Import(string sourcePath, string outputDir, string previewPath, string[] keys) {
        using (var source = new Bitmap(sourcePath))
        using (var preview = new Bitmap(1152, 704, PixelFormat.Format32bppArgb))
        using (var graphics = Graphics.FromImage(preview))
        using (var font = new Font("Consolas", 10))
        using (var labelBrush = new SolidBrush(Color.FromArgb(221, 193, 118))) {
            if (source.Width != 3520 || source.Height != 2000 || keys.Length != 128) throw new InvalidDataException("Expected the supplied 3520x2000, 16x8 atlas.");
            graphics.Clear(Color.FromArgb(27, 30, 39));
            var results = new Result[128];
            for (int index = 0; index < 128; index++) {
                const int width = 214, height = 205;
                int originX = index % 16 * 220 + 3, originY = index / 16 * 250 + 3;
                var pixels = new Color[width * height];
                var mask = new bool[pixels.Length];
                var seen = new bool[pixels.Length];
                var groups = new List<List<int>>();
                Color background = source.GetPixel(index % 16 * 220 + 3, index / 16 * 250 + 200);
                for (int y = 0; y < height; y++) for (int x = 0; x < width; x++) {
                    int p = y * width + x; Color color = source.GetPixel(originX + x, originY + y);
                    pixels[p] = color;
                    mask[p] = !(Math.Abs(color.R - background.R) <= 3 && Math.Abs(color.G - background.G) <= 3 && Math.Abs(color.B - background.B) <= 3);
                }
                List<int> largest = null;
                for (int p = 0; p < mask.Length; p++) {
                    if (!mask[p] || seen[p]) continue;
                    var component = new List<int>(); var queue = new Queue<int>(); queue.Enqueue(p); seen[p] = true;
                    while (queue.Count > 0) {
                        int current = queue.Dequeue(); component.Add(current); int cx = current % width, cy = current / width;
                        for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) {
                            int x = cx + dx, y = cy + dy;
                            if (x < 0 || x >= width || y < 0 || y >= height) continue;
                            int next = y * width + x; if (!mask[next] || seen[next]) continue;
                            seen[next] = true; queue.Enqueue(next);
                        }
                    }
                    groups.Add(component); if (largest == null || component.Count > largest.Count) largest = component;
                }
                if (largest == null || largest.Count < 100) throw new InvalidDataException("Empty artwork " + (index + 1));
                int lx = width, ly = height, rx = 0, by = 0;
                foreach (int p in largest) { lx = Math.Min(lx, p % width); ly = Math.Min(ly, p / width); rx = Math.Max(rx, p % width); by = Math.Max(by, p / width); }
                // Discard tiny atlas corner marks; preserve nearby sparks and all substantive detached parts.
                foreach (var group in groups) if (group.Count < 48) {
                    bool near = false;
                    foreach (int p in group) { int x = p % width, y = p / width; if (x >= lx - 20 && x <= rx + 20 && y >= ly - 20 && y <= by + 20) { near = true; break; } }
                    if (!near) foreach (int p in group) mask[p] = false;
                }
                int left = width, top = height, right = 0, bottom = 0;
                for (int p = 0; p < mask.Length; p++) if (mask[p]) { left = Math.Min(left, p % width); top = Math.Min(top, p / width); right = Math.Max(right, p % width); bottom = Math.Max(bottom, p / width); }
                int bw = right - left + 1, bh = bottom - top + 1;
                double scale = 44.0 / Math.Max(bw, bh);
                int dw = Math.Max(1, (int)Math.Round(bw * scale)), dh = Math.Max(1, (int)Math.Round(bh * scale));
                int opaque = 0;
                using (var sprite = new Bitmap(48, 48, PixelFormat.Format32bppArgb)) {
                    int ox = (48 - dw) / 2, oy = (48 - dh) / 2;
                    for (int y = 0; y < dh; y++) for (int x = 0; x < dw; x++) {
                        int sx = left + Math.Min(bw - 1, (int)((x + .5) * bw / dw));
                        int sy = top + Math.Min(bh - 1, (int)((y + .5) * bh / dh));
                        int p = sy * width + sx;
                        if (!mask[p]) continue;
                        sprite.SetPixel(ox + x, oy + y, Color.FromArgb(255, pixels[p].R, pixels[p].G, pixels[p].B)); opaque++;
                    }
                    if (opaque < 80) throw new InvalidDataException("Sprite too empty " + (index + 1));
                    sprite.Save(Path.Combine(outputDir, keys[index] + ".png"), ImageFormat.Png);
                    graphics.DrawImageUnscaled(sprite, index % 16 * 72 + 12, index / 16 * 88 + 6);
                    graphics.DrawString((index + 1).ToString("000"), font, labelBrush, index % 16 * 72 + 21, index / 16 * 88 + 62);
                }
                results[index] = new Result { Number = index + 1, Key = keys[index], SourceBounds = new[] { originX + left, originY + top, bw, bh }, OpaquePixels = opaque };
            }
            preview.Save(previewPath, ImageFormat.Png); return results;
        }
    }
}
'@
$results = [RelicSpriteImporter]::Import([IO.Path]::GetFullPath($Source), $outputDir, (Join-Path $previewDir 'RelicSpritesPreview.png'), [string[]]$entries.key)
$manifest = [ordered]@{
    source = 'Art/Source/RelicCatalog001-128.png'
    sha256 = (Get-FileHash -LiteralPath $Source -Algorithm SHA256).Hash.ToLowerInvariant()
    grid = @(16, 8)
    size = @(48, 48)
    method = 'Supplied atlas; labels and flat background excluded; nearest-neighbor sampling; original palette retained.'
    entries = @($results | ForEach-Object { [ordered]@{ number=$_.Number; key=$_.Key; source_bounds=$_.SourceBounds; opaque_pixels=$_.OpaquePixels; texture="MythicRelicsTerraria/Assets/Relics/$($_.Key)" } })
}
$manifest | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $Root 'Documentation/relic-art-manifest.json') -Encoding utf8
Write-Output "SPRITES_IMPORTED $($results.Count) transparent sprites; 48x48; original palette."
