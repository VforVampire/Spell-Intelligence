# Selects the Spell Intelligence detail panel. Needs [HUD] DetailControl = true at game start.
param(
    [Parameter(Mandatory)][ValidateSet('Enemy', 'Spell', 'Element', 'Combat', 'Close')][string]$View,
    [ValidateRange(1, 8)][int]$Slot = 1,
    [string]$Root = "$env:LOCALAPPDATA\SpellIntelligence\Bootstrap\SI-T005"
)
$ErrorActionPreference = 'Stop'
$marker = Join-Path $Root 'si-t043-intelligence-detail-open'
if ($View -eq 'Close') {
    if (Test-Path -LiteralPath $marker) { Remove-Item -LiteralPath $marker }
    return
}
$null = New-Item -ItemType Directory -Force -Path $Root
# The plugin reads plain ASCII: empty for Enemy, "combat", otherwise "spell N" or "element N". No BOM.
$text = if ($View -eq 'Enemy') { '' } elseif ($View -eq 'Combat') { 'combat' } else { "$($View.ToLowerInvariant()) $Slot" }
[IO.File]::WriteAllText($marker, $text, [Text.Encoding]::ASCII)
