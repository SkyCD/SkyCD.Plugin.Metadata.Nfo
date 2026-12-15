param([string]$Configuration = 'Release')

$env:SKYCD_VERIFY_ORIGINAL_NFOS = '1'
dotnet test "$PSScriptRoot/../tests/SkyCD.Plugin.Metadata.Nfo.Tests/SkyCD.Plugin.Metadata.Nfo.Tests.csproj" --configuration $Configuration --no-build --filter 'FullyQualifiedName~OriginalSceneNfoTests'
exit $LASTEXITCODE
