$ErrorActionPreference = "Stop"
$WarningPreference = "SilentlyContinue"

. "$PSScriptRoot\ConnectTeamsApp.ps1"

$results = @(
    Get-CsInboundBlockedNumberPattern |
    Select-Object `
        Identity,
        Description,
        Pattern,
        Enabled
)

# -InputObject keeps this an array for zero or one results.
ConvertTo-Json `
    -InputObject $results `
    -Depth 3 `
    -Compress