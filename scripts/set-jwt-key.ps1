# Creates a random JWT signing key and saves it in .NET user-secrets, outside the repo.
# Run once per machine. Running it again makes a new key, so everyone has to log in again.
$bytes = New-Object byte[] 48
[Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
$key = [Convert]::ToBase64String($bytes)

# Out-Null, because this command would print the key.
dotnet user-secrets set "Jwt:Key" $key --project "$PSScriptRoot/../backend/SplitMate.Api" | Out-Null

if ($LASTEXITCODE -eq 0) { Write-Host "JWT key saved in user-secrets." }
else { Write-Host "Could not save the JWT key."; exit 1 }
