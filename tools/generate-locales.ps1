# Regenerate <Strings>/<locale>/Resources.resw from en-US + i18n_*.json packs.
#
#   powershell -File generate-locales.ps1 -StringsDir MyApp\Strings -PacksDir tools
#
# Pack format: { "tr-TR": { "Key": "value", ... }, "pl-PL": { ... } }. Packs are applied in
# file-name order (later wins); top-level names that aren't locale tags are ignored.
#
# - en-US is the key list and fallback. Keys listed under "en-US" in a pack but missing
#   from en-US Resources.resw are appended to it.
# - Every other locale = its existing resw values, overlaid with pack values; anything
#   still missing falls back to English (reported as WARN).
# - Fails when a translation drops or changes a {n} placeholder.

param(
    [Parameter(Mandatory)] [string]$StringsDir,
    [Parameter(Mandatory)] [string]$PacksDir
)
$ErrorActionPreference = "Stop"
$strings = (Resolve-Path $StringsDir).Path
$packsRoot = (Resolve-Path $PacksDir).Path
$enPath = Join-Path $strings "en-US\Resources.resw"
$utf8 = New-Object Text.UTF8Encoding($true)

function Read-Resw([string]$path) {
    $map = [ordered]@{}
    if (Test-Path $path) {
        $doc = New-Object Xml.XmlDocument
        $doc.PreserveWhitespace = $true
        $doc.Load($path)
        foreach ($d in $doc.root.SelectNodes("data")) {
            if (-not $map.Contains($d.name)) { $map[$d.name] = $d.SelectSingleNode("value").InnerText }
        }
    }
    $map
}

function Get-Placeholders([string]$s) {
    (([regex]::Matches($s, '\{\d+(:[^}]*)?\}') | ForEach-Object { $_.Value } | Sort-Object) -join ',')
}

# Merge packs in file-name order; later packs win.
$packs = @{}
foreach ($file in Get-ChildItem $packsRoot -Filter "i18n_*.json" | Sort-Object Name) {
    $json = Get-Content $file.FullName -Raw -Encoding UTF8 | ConvertFrom-Json
    foreach ($locale in $json.PSObject.Properties) {
        # Flat packs (e.g. i18n_en_us.json: key -> value) are source dumps, not locale maps.
        if ($locale.Name -notmatch '^[a-z]{2,3}-[A-Z]{2}$') { continue }
        if (-not $packs.ContainsKey($locale.Name)) { $packs[$locale.Name] = @{} }
        foreach ($kv in $locale.Value.PSObject.Properties) { $packs[$locale.Name][$kv.Name] = [string]$kv.Value }
    }
}

# 1) en-US: append new keys.
$enDoc = New-Object Xml.XmlDocument
$enDoc.PreserveWhitespace = $true
$enDoc.Load($enPath)
$en = Read-Resw $enPath
$added = 0
if ($packs.ContainsKey("en-US")) {
    foreach ($key in ($packs["en-US"].Keys | Sort-Object)) {
        if ($en.Contains($key)) { continue }
        $data = $enDoc.CreateElement("data")
        $data.SetAttribute("name", $key)
        $space = $enDoc.CreateAttribute("xml", "space", "http://www.w3.org/XML/1998/namespace")
        $space.Value = "preserve"
        [void]$data.Attributes.Append($space)
        $value = $enDoc.CreateElement("value")
        $value.InnerText = $packs["en-US"][$key]
        [void]$data.AppendChild($value)
        [void]$enDoc.root.AppendChild($enDoc.CreateWhitespace("  "))
        [void]$enDoc.root.AppendChild($data)
        [void]$enDoc.root.AppendChild($enDoc.CreateWhitespace("`r`n"))
        $added++
    }
}
if ($added -gt 0) {
    $w = New-Object IO.StreamWriter($enPath, $false, $utf8)
    $enDoc.Save($w); $w.Close()
    $en = Read-Resw $enPath
}
"en-US: $($en.Count) keys (+$added new)"

# 2) Other locales.
$locales = @($packs.Keys) + @(Get-ChildItem $strings -Directory | ForEach-Object Name) |
    Where-Object { $_ -ne "en-US" -and $_ -match '^[a-z]{2,3}-[A-Z]{2}$' } | Sort-Object -Unique
$errors = 0
foreach ($locale in $locales) {
    $path = Join-Path $strings "$locale\Resources.resw"
    $values = Read-Resw $path
    if ($packs.ContainsKey($locale)) {
        foreach ($k in $packs[$locale].Keys) { $values[$k] = $packs[$locale][$k] }
    }

    $doc = New-Object Xml.XmlDocument
    $doc.PreserveWhitespace = $true
    $doc.Load($enPath)
    $filled = 0
    foreach ($d in $doc.root.SelectNodes("data")) {
        $node = $d.SelectSingleNode("value")
        $enValue = $node.InnerText
        if ($values.Contains($d.name) -and $values[$d.name] -ne "") {
            $t = $values[$d.name]
            if ((Get-Placeholders $t) -ne (Get-Placeholders $enValue)) {
                Write-Host "ERROR $locale/$($d.name): placeholders '$(Get-Placeholders $t)' vs en '$(Get-Placeholders $enValue)'" -ForegroundColor Red
                $errors++
            }
            $node.InnerText = $t
        }
        else {
            $filled++
        }
    }

    New-Item -ItemType Directory -Force (Split-Path $path) | Out-Null
    $w = New-Object IO.StreamWriter($path, $false, $utf8)
    $doc.Save($w); $w.Close()
    "{0}: written ({1} keys fell back to en-US)" -f $locale, $filled
}

if ($errors -gt 0) { throw "$errors placeholder error(s)" }
