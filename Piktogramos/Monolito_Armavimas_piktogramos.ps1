# Monolito_Armavimas piktogramos (STRUCTUS komponentų stilius 2026-12-01, „A variantas“ – izometrinė, 256 x 256, 24 bit).
#   Uzpildymo_Betono_Armavimas        – užpildymo juosta tarp dviejų HC plokščių: O apkaba gale, C lankstiniai ir išilginiai viršuje.
#   Monolitiniu_Ruozu_Kampu_Armavimas – dvi juostos L kampu: L lankstiniai viršuje.
# Esamos detalės – pilkos, komponento rezultatas (strypai) – oranžinis. Skliaustai – pikselis į pikselį.
#   powershell -ExecutionPolicy Bypass -File Piktogramos\Monolito_Armavimas_piktogramos.ps1 [-OutDir Piktogramos]
param([string]$OutDir = $PSScriptRoot)
Add-Type -AssemblyName System.Drawing

function C([string]$hex) { [Drawing.ColorTranslator]::FromHtml($hex) }
$bg = C "#4B5058"; $orange = C "#FF8200"
$cFront = C "#D3D7DC"; $cTop = C "#EEF0F2"; $cEnd = C "#A3A9B1"; $cHole = C "#6E747C"; $cEdge = C "#2F333A"
$cSlabTop = C "#E2E5E9"; $cSlabFront = C "#C4C8CE"

# ---------------- izometrija ----------------
$script:k = 1.0; $script:ox = 0.0; $script:oy = 0.0
$C30 = [Math]::Cos([Math]::PI / 6)
function P([double]$x, [double]$y, [double]$z) {
    New-Object Drawing.PointF ([float]($script:ox + ($x - $y) * $C30 * $script:k)), ([float]($script:oy + (($x + $y) * 0.5 - $z) * $script:k))
}
# mastelis ir centras pagal visų dėžių kampus: rėmas tarp skliaustų x 72..184, y 66..190
function Fit($boxes) {
    $script:k = 1.0; $script:ox = 0.0; $script:oy = 0.0
    $xs = @(); $ys = @()
    foreach ($b in $boxes) {
        foreach ($x in $b[0], $b[1]) { foreach ($y in $b[2], $b[3]) { foreach ($z in $b[4], $b[5]) {
            $p = P $x $y $z; $xs += $p.X; $ys += $p.Y } } }
    }
    $x0 = ($xs | Measure-Object -Minimum).Minimum; $x1 = ($xs | Measure-Object -Maximum).Maximum
    $y0 = ($ys | Measure-Object -Minimum).Minimum; $y1 = ($ys | Measure-Object -Maximum).Maximum
    $script:k = [Math]::Min(124.0 / ($x1 - $x0), 124.0 / ($y1 - $y0))
    $script:ox = 128.0 - ($x0 + $x1) / 2 * $script:k
    $script:oy = 128.0 - ($y0 + $y1) / 2 * $script:k
}

function NewIcon {
    $bmp = New-Object Drawing.Bitmap 256, 256, ([Drawing.Imaging.PixelFormat]::Format24bppRgb)
    $g = [Drawing.Graphics]::FromImage($bmp)
    $g.Clear($bg)
    # STRUCTUS skliaustai – pikselis į pikselį
    $g.SmoothingMode = [Drawing.Drawing2D.SmoothingMode]::None
    $br = New-Object Drawing.SolidBrush $orange
    $g.FillRectangle($br, 53, 48, 150, 11); $g.FillRectangle($br, 53, 59, 11, 21); $g.FillRectangle($br, 192, 59, 11, 21)
    $g.FillRectangle($br, 53, 196, 150, 11); $g.FillRectangle($br, 53, 175, 11, 21); $g.FillRectangle($br, 192, 175, 11, 21)
    $br.Dispose()
    $g.SmoothingMode = [Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.PixelOffsetMode = [Drawing.Drawing2D.PixelOffsetMode]::HighQuality
    return @($bmp, $g)
}

function Poly($g, [Drawing.Color]$col, [Drawing.PointF[]]$p) {
    $br = New-Object Drawing.SolidBrush $col; $g.FillPolygon($br, $p); $br.Dispose()
    $pen = New-Object Drawing.Pen $cEdge, 1.5; $pen.LineJoin = [Drawing.Drawing2D.LineJoin]::Round
    $g.DrawPolygon($pen, $p); $pen.Dispose()
}

# Matomi paviršiai: viršus (z1), galas (x = x1), priekis (y = y1)
function Block($g, $b, [Drawing.Color]$top, [Drawing.Color]$front, [Drawing.Color]$end) {
    $x0, $x1, $y0, $y1, $z0, $z1 = $b
    Poly $g $top @((P $x0 $y0 $z1), (P $x1 $y0 $z1), (P $x1 $y1 $z1), (P $x0 $y1 $z1))
    Poly $g $end @((P $x1 $y0 $z0), (P $x1 $y1 $z0), (P $x1 $y1 $z1), (P $x1 $y0 $z1))
    Poly $g $front @((P $x0 $y1 $z0), (P $x1 $y1 $z0), (P $x1 $y1 $z1), (P $x0 $y1 $z1))
}

# Apskritimas priekyje (plokštuma y), x-z koordinatėmis
function Hole($g, [double]$cx, [double]$y, [double]$cz, [double]$r, [Drawing.Color]$col) {
    $pts = @(); for ($i = 0; $i -lt 24; $i++) { $a = 2 * [Math]::PI * $i / 24; $pts += P ($cx + $r * [Math]::Cos($a)) $y ($cz + $r * [Math]::Sin($a)) }
    $br = New-Object Drawing.SolidBrush $col; $g.FillPolygon($br, [Drawing.PointF[]]$pts); $br.Dispose()
    $pen = New-Object Drawing.Pen $cEdge, 1.2; $g.DrawPolygon($pen, [Drawing.PointF[]]$pts); $pen.Dispose()
}

function BarPen([double]$w) {
    $p = New-Object Drawing.Pen $orange, $w
    $p.StartCap = [Drawing.Drawing2D.LineCap]::Round; $p.EndCap = [Drawing.Drawing2D.LineCap]::Round
    $p.LineJoin = [Drawing.Drawing2D.LineJoin]::Round
    return $p
}

function Save($bmp, $g, [string]$name) {
    $g.Dispose()
    $bmp.Save((Join-Path $OutDir ($name + ".bmp")), [Drawing.Imaging.ImageFormat]::Bmp)
    $bmp.Save((Join-Path $OutDir ($name + ".png")), [Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
    "OK " + $name
}

# ================= Uzpildymo_Betono_Armavimas =================
# v1.4 (Jono eskizas 2026-12-01): viena HC plokštė – x išilgai plokštės (tarpsnio), y – plotis, z – aukštis.
# Tuštumos matomos plokštės gale (x = L). C lankstinys – siūlėje prie tolimojo šono (y < 0): viršutinė ir apatinė
# kojelės išilgai plokštės, nugarėlė – už plokštės galo (užpildymo juostoje).
$L = 150.0; $W = 72.0; $H = 26.0
$slab = @(0.0, $L, 0.0, $W, 0.0, $H)
$bx0 = $L * 0.40; $bx1 = $L + 10.0; $by = -4.0; $bz0 = 4.0; $bz1 = $H - 4.0
Fit @($slab, @($bx0, $bx1, $by, $W, 0.0, $H))
$bmp, $g = NewIcon
Block $g $slab $cTop $cFront $cEnd
# tuštumos plokštės gale (plokštuma x = L)
function HoleX($g, [double]$x, [double]$cy, [double]$cz, [double]$r, [Drawing.Color]$col) {
    $pts = @(); for ($i = 0; $i -lt 24; $i++) { $a = 2 * [Math]::PI * $i / 24; $pts += P $x ($cy + $r * [Math]::Cos($a)) ($cz + $r * [Math]::Sin($a)) }
    $br = New-Object Drawing.SolidBrush $col; $g.FillPolygon($br, [Drawing.PointF[]]$pts); $br.Dispose()
    $pen = New-Object Drawing.Pen $cEdge, 1.2; $g.DrawPolygon($pen, [Drawing.PointF[]]$pts); $pen.Dispose()
}
foreach ($f in 0.3, 0.7) { HoleX $g $L ($W * $f) ($H / 2) 7.0 $cHole }
# C lankstinys (oranžinis – komponento rezultatas)
$pen = BarPen 3.6
$g.DrawLines($pen, [Drawing.PointF[]]@((P $bx0 $by $bz1), (P $bx1 $by $bz1), (P $bx1 $by $bz0), (P $bx0 $by $bz0)))
$pen.Dispose()
Save $bmp $g "Uzpildymo_Betono_Armavimas"

# ================= Monolitiniu_Ruozu_Kampu_Armavimas =================
# 2-oji juosta išilgai y (galas – x = 40), 1-oji – išilgai x priekyje (y 110..150). Kampas x 0..40, y 110..150.
$H = 36.0
$s2 = @(0.0, 40.0, 0.0, 110.0, 0.0, $H); $s1 = @(0.0, 160.0, 110.0, 150.0, 0.0, $H)
Fit @($s2, $s1)
$bmp, $g = NewIcon
Block $g $s2 $cTop $cFront $cEnd
Block $g $s1 $cTop $cFront $cEnd
$pen = BarPen 3.4
$o = 8.0; $i = 32.0
# išorė–išorė, išorė(1)–vidus(2), vidus(1)–išorė(2) – viršuje
$g.DrawLines($pen, [Drawing.PointF[]]@((P 150 (150 - $o) $H), (P $o (150 - $o) $H), (P $o 10 $H)))
$g.DrawLines($pen, [Drawing.PointF[]]@((P 140 (150 - $o - 6) $H), (P ($i) (150 - $o - 6) $H), (P ($i) 20 $H)))
$g.DrawLines($pen, [Drawing.PointF[]]@((P 130 (110 + $o) $H), (P ($o + 6) (110 + $o) $H), (P ($o + 6) 30 $H)))
$pen.Dispose()
Save $bmp $g "Monolitiniu_Ruozu_Kampu_Armavimas"
