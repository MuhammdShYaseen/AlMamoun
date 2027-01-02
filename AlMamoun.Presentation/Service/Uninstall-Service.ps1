#Requires -Version 5.1
#Requires -RunAsAdministrator
<#
    يزيل خدمة المأمون وما أنشأه Install-Service.ps1. القاعدة والنسخ الاحتياطية والصور تبقى كما هي.
    -SqlServer: السيرفر الذي فيه حساب الخدمة. القواعد التي تملكها الخدمة تنتقل ملكيتها إلى من يشغّل هذا الملف.
#>
param([string]$SqlServer = '.')
$ErrorActionPreference = 'Stop'
$service = 'AlMamoun'; $account = "NT SERVICE\$service"; $target = Join-Path $env:ProgramFiles 'AlMamoun'

$existing = Get-Service $service -ErrorAction SilentlyContinue
if ($existing) {
    if ($existing.Status -ne 'Stopped') { Stop-Service $service; $existing.WaitForStatus('Stopped', [TimeSpan]::FromSeconds(60)) }

    $connection = New-Object Data.SqlClient.SqlConnection "Server=$SqlServer;Database=master;Integrated Security=true"
    $connection.Open()
    try {
        $command = $connection.CreateCommand()
        $command.CommandText = @"
IF SUSER_ID(N'$account') IS NOT NULL
BEGIN
    DECLARE @sql nvarchar(max) = N'';
    SELECT @sql += N'ALTER AUTHORIZATION ON DATABASE::' + QUOTENAME(name) + N' TO ' + QUOTENAME(SUSER_SNAME()) + N';' FROM sys.databases WHERE owner_sid = SUSER_SID(N'$account');
    EXEC (@sql);
    DROP LOGIN [$account];
END
"@
        [void]$command.ExecuteNonQuery()
    } finally { $connection.Dispose() }

    sc.exe delete $service | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "Could not delete the service ($LASTEXITCODE)." }
}
Get-NetFirewallRule -Name 'AlMamoun-Https' -ErrorAction SilentlyContinue | Remove-NetFirewallRule
Get-ChildItem Cert:\LocalMachine\My | Where-Object { $_.Subject -eq 'CN=AlMamoun Server' } | ForEach-Object { Remove-Item -Path $_.PSPath -DeleteKey }
if ([Diagnostics.EventLog]::SourceExists('AlMamoun.Presentation')) { Remove-EventLog -Source 'AlMamoun.Presentation' }
Remove-Item (Join-Path $env:ProgramData 'AlMamoun\Keys') -Recurse -Force -ErrorAction SilentlyContinue
if (Test-Path (Join-Path $target 'AlMamoun.Presentation.exe')) { Remove-Item $target -Recurse -Force }
Write-Host 'AlMamoun service was removed. The databases, backups and pictures were not touched.'
