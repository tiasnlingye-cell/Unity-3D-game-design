$ErrorActionPreference='Stop'
Push-Location (Split-Path $PSScriptRoot)
try {
    $ref=New-Item -ItemType Directory -Path Check/obj/ref -Force
    if (!(Test-Path "Check/obj/ref/lib/netstandard2.0/UnityEngine.CoreModule.dll")) {
        Invoke-WebRequest 'https://api.nuget.org/v3-flatcontainer/unityengine.modules/2021.3.33/unityengine.modules.2021.3.33.nupkg' -OutFile Check/obj/ref/modules.zip
        Expand-Archive Check/obj/ref/modules.zip Check/obj/ref -Force
    }
    dotnet build Check -p:RestoreFallbackFolders="$($ref.FullName)" -v:q
    if ($LASTEXITCODE) {throw 'Compile failed'}
    dotnet run --project Check --no-build
    if ($LASTEXITCODE) {throw 'Test failed'}
} finally { Pop-Location }
