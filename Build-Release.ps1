param([string]$DotNet = 'dotnet')
$ErrorActionPreference = 'Stop'
[xml]$project = Get-Content (Join-Path $PSScriptRoot 'SkyLand.csproj')
$version = [string]$project.Project.PropertyGroup.Version
$output = Join-Path $PSScriptRoot ('release-v' + $version)
$payload = Join-Path $output 'payload'
& $DotNet publish (Join-Path $PSScriptRoot 'SkyLand.csproj') -c Release -r win-x64 --self-contained false -o $payload -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
if ($LASTEXITCODE -ne 0) { throw 'Falha ao compilar o aplicativo.' }
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$app = Join-Path $payload 'SKY LAND.exe'
$launcher = Join-Path $output 'SKY LAND.exe'
$assemblyInfo = Join-Path $output 'LauncherVersion.cs'
[IO.File]::WriteAllText($assemblyInfo, ('[assembly:System.Reflection.AssemblyFileVersion("' + $version + '")]'))
& $compiler /nologo /target:winexe /platform:x64 /optimize+ "/out:$launcher" "/win32icon:$PSScriptRoot\Assets\app.ico" "/win32manifest:$PSScriptRoot\app.manifest" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll "/resource:$app,SkyLand.App" (Join-Path $PSScriptRoot 'Bootstrapper\Launcher.cs') $assemblyInfo
if ($LASTEXITCODE -ne 0) { throw 'Falha ao compilar o iniciador.' }
Get-Item -LiteralPath $launcher | Select-Object FullName, Length
