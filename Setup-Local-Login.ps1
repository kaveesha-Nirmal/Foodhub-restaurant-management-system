$ErrorActionPreference = "Stop"

function Set-LoginValue($variableName, $prompt) {
    $value = Read-Host $prompt
    if ([string]::IsNullOrWhiteSpace($value)) { throw "$prompt cannot be empty." }
    [Environment]::SetEnvironmentVariable($variableName, $value, "User")
}

function Set-LoginPassword($variableName, $prompt) {
    $secureValue = Read-Host $prompt -AsSecureString
    $pointer = [IntPtr]::Zero
    try {
        $pointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secureValue)
        $plainValue = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($pointer)
        if ([string]::IsNullOrEmpty($plainValue)) { throw "$prompt cannot be empty." }
        [Environment]::SetEnvironmentVariable($variableName, $plainValue, "User")
    }
    finally {
        if ($pointer -ne [IntPtr]::Zero) { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($pointer) }
        $plainValue = $null
    }
}

Set-LoginValue "FOODHUB_ADMIN_USERNAME" "Admin username"
Set-LoginPassword "FOODHUB_ADMIN_PASSWORD" "Admin password"
Set-LoginValue "FOODHUB_STAFF_USERNAME" "Staff username"
Set-LoginPassword "FOODHUB_STAFF_PASSWORD" "Staff password"
Set-LoginValue "FOODHUB_RIDER_USERNAME" "Rider username"
Set-LoginPassword "FOODHUB_RIDER_PASSWORD" "Rider password"

$sqlServer = Read-Host "SQL Server name (press Enter to use localhost)"
if (-not [string]::IsNullOrWhiteSpace($sqlServer)) {
    [Environment]::SetEnvironmentVariable("FOODHUB_SQL_SERVER", $sqlServer, "User")
}

$sqlDatabase = Read-Host "Database name (press Enter to use FoodHub)"
if (-not [string]::IsNullOrWhiteSpace($sqlDatabase)) {
    [Environment]::SetEnvironmentVariable("FOODHUB_SQL_DATABASE", $sqlDatabase, "User")
}

Write-Host "Local FoodHub settings saved for your Windows user. Restart Visual Studio before running the app."
