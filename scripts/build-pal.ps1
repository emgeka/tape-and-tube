# SPDX-License-Identifier: GPL-3.0-only
. "$PSScriptRoot/environment.ps1"
$Source = Join-Path $ProjectRoot 'native/pal'
$Vendor = Join-Path $Source 'vendor/PAL-CRT'
$Pin = Get-Content -Raw -LiteralPath (Join-Path $Source 'upstream.json') | ConvertFrom-Json
foreach ($File in $Pin.files.PSObject.Properties) {
    if ((Get-FileHash -LiteralPath (Join-Path $Vendor $File.Name)).Hash.ToLowerInvariant() -ne $File.Value) {
        throw "PAL-CRT source checksum mismatch: $($File.Name)"
    }
}

$Build = Join-Path $ProjectRoot 'runtime/pal-build'
New-Item -ItemType Directory -Force $Build | Out-Null
$Core = Join-Path $Build 'pal_core.c'
# Reset the delay line at each decoded picture so seeking and export agree.
$Text = Get-Content -Raw -LiteralPath (Join-Path $Vendor 'pal_core.c')
$Declaration = 'static struct { int u, v; } delay_line[AV_LEN + 1];'
$Locals = '    int field, ratio;'
if (-not $Text.Contains($Declaration) -or -not $Text.Contains($Locals)) { throw 'PAL-CRT delay-line patch no longer applies.' }
$Reset = $Locals + [Environment]::NewLine + '    struct { int u, v; } delay_line[AV_LEN + 1] = {{0}};'
$Text.Replace($Declaration, '').Replace($Locals, $Reset) | Set-Content -LiteralPath $Core -NoNewline -Encoding ascii
$Dll = Join-Path $Build 'tapetube_pal.dll'
$Arguments = @('-O3', '-fwrapv', '-shared', '-static', '-Wl,--exclude-all-symbols', '-I', $Vendor,
    (Join-Path $Source 'host.c'), (Join-Path $Vendor 'pal.c'), $Core, '-o', $Dll)
& (Join-Path $ProjectRoot '.tools/mingw64/bin/gcc.exe') @Arguments
Assert-NativeExit 'PAL-CRT bauen'
Copy-Item -LiteralPath $Dll -Destination (Join-Path $ProjectRoot 'runtime/tapetube_pal.dll') -Force
