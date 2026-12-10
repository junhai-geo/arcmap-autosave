#Requires -Version 5.1
[CmdletBinding()]
param(
    [string]$YushangArcGISHome = '',
    [switch]$YushangInstall
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$yushangRoot = $PSScriptRoot
$yushangFramework = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319'
$yushangCompiler = Join-Path $yushangFramework 'csc.exe'
if (-not (Test-Path -LiteralPath $yushangCompiler)) { throw '.NET Framework C# compiler not found.' }

if (-not $YushangArcGISHome) {
    foreach ($yushangKey in @('HKLM:\SOFTWARE\WOW6432Node\ESRI\Desktop10.8', 'HKLM:\SOFTWARE\ESRI\Desktop10.8')) {
        $yushangRegistry = Get-ItemProperty -LiteralPath $yushangKey -Name InstallDir -ErrorAction SilentlyContinue
        if ($yushangRegistry -and $yushangRegistry.InstallDir) { $YushangArcGISHome = $yushangRegistry.InstallDir; break }
    }
}
if (-not $YushangArcGISHome) { throw 'ArcGIS Desktop 10.8 not found. Pass -YushangArcGISHome <Desktop10.8 directory>.' }
$yushangReferences = @(
    (Join-Path $yushangFramework 'System.dll'),
    (Join-Path $yushangFramework 'System.Core.dll'),
    (Join-Path $yushangFramework 'System.Drawing.dll'),
    (Join-Path $yushangFramework 'System.Windows.Forms.dll'),
    (Join-Path $yushangFramework 'System.Xml.dll'),
    (Join-Path $YushangArcGISHome 'bin\ESRI.ArcGIS.Desktop.AddIns.dll')
)
foreach ($yushangAssembly in @('Framework','ArcMapUI','Carto','Editor','Geometry','Geodatabase','System')) {
    $yushangName = "ESRI.ArcGIS.$yushangAssembly"
    $yushangReferences += Join-Path $env:WINDIR "Microsoft.NET\assembly\GAC_MSIL\$yushangName\v4.0_10.8.0.0__8fc3cc631e44ad86\$yushangName.dll"
}
foreach ($yushangReference in $yushangReferences) {
    if (-not (Test-Path -LiteralPath $yushangReference)) { throw "Missing ArcGIS/.NET reference: $yushangReference. Install the matching ArcGIS 10.8 .NET components." }
}
$yushangStage = Join-Path $yushangRoot 'build\Install'
New-Item -ItemType Directory -Path $yushangStage -Force | Out-Null
$yushangDll = Join-Path $yushangStage 'AutoSave108.AddIn.dll'
$yushangArguments = @('/nologo','/target:library','/optimize+','/platform:anycpu','/utf8output',"/out:$yushangDll")
foreach ($yushangReference in $yushangReferences) { $yushangArguments += "/reference:$yushangReference" }
$yushangArguments += @(Get-ChildItem -LiteralPath (Join-Path $yushangRoot 'src') -Filter '*.cs' | Sort-Object Name | ForEach-Object { $_.FullName })
& $yushangCompiler @yushangArguments
if ($LASTEXITCODE -ne 0) { throw "Compilation failed: $LASTEXITCODE" }

Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
$yushangPackage = Join-Path $yushangRoot 'AutoSave108.esriAddIn'
$yushangTemporary = Join-Path $yushangStage ('yushang_' + [guid]::NewGuid().ToString('N') + '.zip')
try {
    $yushangZip = [System.IO.Compression.ZipFile]::Open($yushangTemporary, [System.IO.Compression.ZipArchiveMode]::Create)
    try {
        [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($yushangZip, (Join-Path $yushangRoot 'Config.xml'), 'Config.xml') | Out-Null
        [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($yushangZip, $yushangDll, 'Install/AutoSave108.AddIn.dll') | Out-Null
        foreach ($yushangIcon in (Get-ChildItem -LiteralPath (Join-Path $yushangRoot 'Images') -Filter '*.png' | Sort-Object Name)) {
            [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($yushangZip, $yushangIcon.FullName, "Images/$($yushangIcon.Name)") | Out-Null
        }
    } finally { $yushangZip.Dispose() }
    Move-Item -LiteralPath $yushangTemporary -Destination $yushangPackage -Force
} finally {
    if (Test-Path -LiteralPath $yushangTemporary) { Remove-Item -LiteralPath $yushangTemporary }
}
Write-Host "BUILD PASS: $yushangPackage"
if ($YushangInstall) {
    $yushangInstaller = Join-Path ${env:CommonProgramFiles(x86)} 'ArcGIS\bin\ESRIRegAddIn.exe'
    if (-not (Test-Path -LiteralPath $yushangInstaller)) { throw "Installer not found: $yushangInstaller" }
    $yushangProcess = Start-Process -FilePath $yushangInstaller -ArgumentList "`"$yushangPackage`"", '/s' -Wait -PassThru -WindowStyle Hidden
    try {
        if ($yushangProcess.ExitCode -ne 0) { throw "Installation failed: $($yushangProcess.ExitCode)" }
    } finally { $yushangProcess.Dispose() }
    Write-Host 'INSTALL PASS. Restart ArcMap manually after saving your work.'
}
