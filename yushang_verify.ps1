#Requires -Version 5.1
[CmdletBinding()]
param([switch]$YushangPackage)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$yushangRoot = $PSScriptRoot
$yushangDirectory = Join-Path $yushangRoot 'build\tests'
New-Item -ItemType Directory -Path $yushangDirectory -Force | Out-Null
$yushangExecutable = Join-Path $yushangDirectory 'yushang_config_tests.exe'
$yushangCompiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
& $yushangCompiler /nologo /target:exe /utf8output "/out:$yushangExecutable" (Join-Path $yushangRoot 'src\AutoSaveConfig.cs') (Join-Path $yushangRoot 'tests\yushang_config_tests.cs')
if ($LASTEXITCODE -ne 0) { throw 'Config test compilation failed.' }
& $yushangExecutable
if ($LASTEXITCODE -ne 0) { throw 'Config tests failed.' }

[xml]$yushangManifest = Get-Content -LiteralPath (Join-Path $yushangRoot 'Config.xml') -Raw -Encoding UTF8
$yushangNamespace = New-Object System.Xml.XmlNamespaceManager($yushangManifest.NameTable)
$yushangNamespace.AddNamespace('e', 'http://schemas.esri.com/Desktop/AddIns')
$yushangExtension = $yushangManifest.SelectSingleNode('//e:Extension', $yushangNamespace)
if ($yushangExtension.autoLoad -ne 'true') { throw 'Auto-load must be enabled.' }
$yushangTarget = $yushangManifest.SelectSingleNode('//e:Target', $yushangNamespace)
if ($yushangTarget.version -ne '10.8') { throw 'Unexpected target version.' }
$yushangVersion = $yushangManifest.SelectSingleNode('/e:ESRI.Configuration/e:Version', $yushangNamespace).InnerText
$yushangAssemblyInfo = Get-Content -LiteralPath (Join-Path $yushangRoot 'src\AssemblyInfo.cs') -Raw
if ($yushangAssemblyInfo -notmatch ('AssemblyVersion\("' + [regex]::Escape($yushangVersion) + '\.0"\)')) { throw 'Manifest/assembly version mismatch.' }
$yushangCombo = $yushangManifest.SelectSingleNode('//e:ComboBox[@class="IntervalComboBox"]', $yushangNamespace)
if ($yushangCombo.editable -ne 'true') { throw 'Interval input must be editable.' }
foreach ($yushangElement in $yushangManifest.SelectNodes('//*[@class]', $yushangNamespace)) {
    if (-not (Select-String -Path (Join-Path $yushangRoot 'src\*.cs') -Pattern ('class\s+' + [regex]::Escape($yushangElement.class) + '\b') -Quiet)) { throw "Missing class: $($yushangElement.class)" }
}
Write-Host 'MANIFEST PASS: target, auto-load, editable interval, version and class bindings.'

if ($YushangPackage) {
    $yushangDll = Join-Path $yushangRoot 'build\Install\AutoSave108.AddIn.dll'
    if ([System.Reflection.AssemblyName]::GetAssemblyName($yushangDll).Version.ToString() -ne ($yushangVersion + '.0')) { throw 'Compiled assembly version mismatch.' }
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $yushangZip = [System.IO.Compression.ZipFile]::OpenRead((Join-Path $yushangRoot 'AutoSave108.esriAddIn'))
    try {
        $yushangExpected = @('Config.xml','Install/AutoSave108.AddIn.dll') + @(Get-ChildItem -LiteralPath (Join-Path $yushangRoot 'Images') -Filter '*.png' | ForEach-Object { 'Images/' + $_.Name })
        $yushangActual = @($yushangZip.Entries | ForEach-Object { $_.FullName })
        if (Compare-Object $yushangExpected $yushangActual) { throw 'Package contains missing or unexpected files.' }
        foreach ($yushangEntry in $yushangZip.Entries) {
            $yushangLocal = if ($yushangEntry.FullName -eq 'Install/AutoSave108.AddIn.dll') { Join-Path $yushangRoot 'build\Install\AutoSave108.AddIn.dll' } else { Join-Path $yushangRoot $yushangEntry.FullName }
            $yushangStream = $yushangEntry.Open()
            $yushangHash = [System.Security.Cryptography.SHA256]::Create()
            try { $yushangDigest = [BitConverter]::ToString($yushangHash.ComputeHash($yushangStream)).Replace('-', '') }
            finally { $yushangStream.Dispose(); $yushangHash.Dispose() }
            if ($yushangDigest -ne (Get-FileHash -LiteralPath $yushangLocal -Algorithm SHA256).Hash) { throw "Package mismatch: $yushangLocal" }
        }
        Write-Host "PACKAGE PASS: $($yushangActual.Count) entries; exact content hashes; no bundled SDK."
    } finally { $yushangZip.Dispose() }
}
