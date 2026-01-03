# Stops any running FIMAcademy processes, cleans build outputs and runs the app on fixed ports.
# Run in PowerShell as Administrator from the repository root.

# Stop running processes named FIMAcademy
$p = Get-Process -Name FIMAcademy -ErrorAction SilentlyContinue
if ($p) {
 Write-Host "Stopping existing FIMAcademy processes..."
 $p | ForEach-Object { Stop-Process -Id $_.Id -Force -ErrorAction SilentlyContinue }
 Start-Sleep -Milliseconds500
}

# Remove locked files by repeating Stop-Process if needed
$p = Get-Process -Name FIMAcademy -ErrorAction SilentlyContinue
if ($p) {
 Write-Host "Unable to stop all processes. Please close the app or Visual Studio and try again." -ForegroundColor Red
 exit1
}

# Clean bin/obj for the project
Write-Host "Cleaning bin and obj folders..."
Remove-Item -Recurse -Force -ErrorAction SilentlyContinue .\FIMAcademy\bin\Debug\net8.0
Remove-Item -Recurse -Force -ErrorAction SilentlyContinue .\FIMAcademy\obj\Debug\net8.0

# Run the app on explicit ports
$urls = "http://127.0.0.1:5105;https://127.0.0.1:5106"
Write-Host "Starting app on $urls"
dotnet run --project .\FIMAcademy\FIMAcademy.csproj --urls $urls
