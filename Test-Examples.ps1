$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath $PSScriptRoot
dotnet build DesignPatterns.sln --nologo
if ($LASTEXITCODE -ne 0) { throw "Derleme başarısız" }
$projects = @(Get-ChildItem -LiteralPath $PSScriptRoot -Recurse -Filter '*.csproj' -File | Sort-Object FullName)
if ($projects.Count -ne 23) { throw "23 proje bekleniyor" }
foreach ($project in $projects) {
    Write-Host "Testing $($project.BaseName)"
    if ($project.BaseName -eq 'CompositePattern') {
        '7' | dotnet run --project $project.FullName --no-build
    } else {
        dotnet run --project $project.FullName --no-build
    }
    if ($LASTEXITCODE -ne 0) { throw "Test başarısız: $($project.BaseName)" }
}
Write-Host "23/23 proje çalıştı"
