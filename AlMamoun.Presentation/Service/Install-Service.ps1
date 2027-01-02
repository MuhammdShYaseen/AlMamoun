#Requires -Version 5.1
#Requires -RunAsAdministrator
<#
    يثبّت المأمون خدمة ويندوز تعمل مع الجهاز، ويفتحه للشبكة بـ HTTPS وحده. يُشغّل من مجلد ناتج publish، وتشغيله ثانية يحدّث البرنامج ويبقي الإعدادات.
      dotnet publish AlMamoun.Presentation -c Release -o <folder>
      powershell -ExecutionPolicy Bypass -File <folder>\Service\Install-Service.ps1
    ما يفعله:
      1. ينسخ البرنامج إلى Program Files، ويكتب إعداداته في appsettings.Production.json.
      2. ينشئ الخدمة بحساب خاص بها (NT SERVICE\AlMamoun) بلا كلمة مرور ولا صلاحيات إدارة.
      3. ينشئ شهادة للسيرفر، ويضع نسختها العامة AlMamoun.cer في مجلد البرنامج لتثبيتها على الأجهزة الأخرى.
      4. يعطي حساب الخدمة في SQL Server إنشاء القواعد (dbcreator) وملكية القواعد المذكورة في -Database، وهو ما يلزم للنسخ الاحتياطي والاستعادة.
      5. يفتح منفذ HTTPS في جدار الحماية للشبكة المحلية، ثم يشغّل الخدمة ويتحقق منها.
#>
param(
    # منفذ الشبكة (HTTPS)، ومنفذ الجهاز نفسه (HTTP). عند التحديث تبقى المنافذ السابقة
    [int]$HttpsPort = 5271,
    [int]$LocalPort = 5270,
    [string]$SqlServer = '.',
    # الأولى قاعدة البرنامج، وما بعدها ملفات مرتبطة موجودة من قبل
    [string[]]$Database = @('AlMamoun'),
    # أسماء أو عناوين أخرى يُفتح بها السيرفر، تضاف إلى الشهادة
    [string[]]$Name = @(),
    # يفتح المنفذ حتى لو كانت الشبكة معرّفة في ويندوز "عامة"
    [switch]$AllowPublicNetwork
)
$ErrorActionPreference = 'Stop'
$service = 'AlMamoun'; $account = "NT SERVICE\$service"; $subject = 'AlMamoun Server'; $exeName = 'AlMamoun.Presentation.exe'
$source = Split-Path $PSScriptRoot -Parent
$target = Join-Path $env:ProgramFiles 'AlMamoun'
$keys = Join-Path $env:ProgramData 'AlMamoun\Keys'
$documents = Join-Path ([Environment]::GetFolderPath('CommonDocuments')) 'AlMamoun'
$exe = Join-Path $target $exeName
$settingsFile = Join-Path $target 'appsettings.Production.json'

function Write-Step([string]$text) { Write-Host "- $text" }
# أوامر ويندوز القديمة لا ترمي خطأ عند الفشل
function Invoke-Native([string]$command, [string[]]$arguments) {
    $output = & $command @arguments
    if ($LASTEXITCODE -ne 0) { throw "$command $($arguments -join ' ') failed ($LASTEXITCODE): $output" }
}

if (-not (Test-Path (Join-Path $source $exeName))) { throw "$exeName was not found in $source. Run this script from the output of dotnet publish." }
if ($source.TrimEnd('\') -eq $target) { throw 'Run this script from the publish folder, not from the installed copy.' }

# ── 1. البرنامج وإعداداته ─────────────────────────────────────────────────
$existing = Get-Service $service -ErrorAction SilentlyContinue
if ($existing -and $existing.Status -ne 'Stopped') {
    Write-Step 'Stopping the service'
    Stop-Service $service
    $existing.WaitForStatus('Stopped', [TimeSpan]::FromSeconds(60))
}
Write-Step "Copying the program to $target"
New-Item -ItemType Directory -Force $target | Out-Null
robocopy $source $target /E /XF appsettings.Production.json /R:5 /W:2 /NFL /NDL /NJH /NJS /NP | Out-Null
if ($LASTEXITCODE -ge 8) { throw "Could not copy the program ($LASTEXITCODE)." }

if (Test-Path $settingsFile) {
    Write-Step 'Keeping the current settings (appsettings.Production.json)'
    $settings = Get-Content $settingsFile -Raw -Encoding UTF8 | ConvertFrom-Json
    $HttpsPort = ([uri]($settings.Kestrel.Endpoints.Https.Url -replace '://[^:/]+', '://localhost')).Port
    $LocalPort = ([uri]$settings.Kestrel.Endpoints.Local.Url).Port
} else {
    $settings = [ordered]@{
        ConnectionStrings = [ordered]@{ AlMamoun = "Server=$SqlServer;Database=$($Database[0]);Trusted_Connection=True;TrustServerCertificate=True" }
        Auth = [ordered]@{ KeysFolder = $keys }
        Kestrel = [ordered]@{ Endpoints = [ordered]@{
            Local = [ordered]@{ Url = "http://localhost:$LocalPort" }
            # شهادة موقّعة من نفسها، فلا يعرفها ويندوز: AllowInvalid
            Https = [ordered]@{ Url = "https://*:$HttpsPort"; Certificate = [ordered]@{ Subject = $subject; Store = 'My'; Location = 'LocalMachine'; AllowInvalid = $true } }
        } }
    }
    [IO.File]::WriteAllText($settingsFile, ($settings | ConvertTo-Json -Depth 8))
}

# ── 2. الخدمة ─────────────────────────────────────────────────────────────
if (-not $existing) {
    Write-Step "Creating the service $service"
    # على الجهاز نفسه تنتظر الخدمة SQL Server عند تشغيل الجهاز
    $sqlService = if ($SqlServer -match '^(\.|\(local\)|localhost)$') { 'MSSQLSERVER' } elseif ($SqlServer -match '^(\.|\(local\)|localhost)\\(.+)$') { "MSSQL`$$($Matches[2])" }
    $options = @{ Name = $service; BinaryPathName = "`"$exe`""; DisplayName = 'AlMamoun Server'; Description = 'AlMamoun accounting server'; StartupType = 'Automatic' }
    if ($sqlService -and (Get-Service $sqlService -ErrorAction SilentlyContinue)) { $options.DependsOn = $sqlService }
    New-Service @options | Out-Null
}
Invoke-Native sc.exe @('config', $service, 'obj=', $account)
Invoke-Native sc.exe @('failure', $service, 'reset=', '86400', 'actions=', 'restart/5000/restart/30000/restart/60000')
# سجل الأحداث: إنشاء المصدر يلزمه مدير، والخدمة ليست كذلك
if (-not [Diagnostics.EventLog]::SourceExists('AlMamoun.Presentation')) { New-EventLog -LogName Application -Source 'AlMamoun.Presentation' }

Write-Step 'Setting the folder permissions'
New-Item -ItemType Directory -Force $keys, $documents | Out-Null
# مفاتيح الجلسات: من يقرؤها يدخل باسم أي مستخدم
Invoke-Native icacls.exe @($keys, '/inheritance:r', '/grant:r', '*S-1-5-18:(OI)(CI)F', '*S-1-5-32-544:(OI)(CI)F', "${account}:(OI)(CI)M", '/Q')
Invoke-Native icacls.exe @($documents, '/grant', "${account}:(OI)(CI)M", '/Q')

# ── 3. الشهادة ────────────────────────────────────────────────────────────
$addresses = @(Get-NetIPAddress -AddressFamily IPv4 | Where-Object { $_.IPAddress -notmatch '^(127\.|169\.254\.)' } | ForEach-Object { $_.IPAddress })
$wanted = @(@($env:COMPUTERNAME, [Net.Dns]::GetHostEntry('').HostName, 'localhost') + $Name + $addresses | Where-Object { $_ } | ForEach-Object { $_.ToLowerInvariant() } | Select-Object -Unique)
$certificate = Get-ChildItem Cert:\LocalMachine\My | Where-Object { $_.Subject -eq "CN=$subject" -and $_.HasPrivateKey -and $_.NotAfter -gt (Get-Date).AddDays(30) } |
    Sort-Object NotAfter -Descending | Select-Object -First 1
# الشهادة السابقة تبقى ما دامت صالحة، حتى لا يُعاد تثبيتها على الأجهزة. الاسم الجديد المطلوب وحده يستدعي غيرها
if ($certificate) {
    $known = $certificate.Extensions | Where-Object { $_.Oid.Value -eq '2.5.29.17' } | ForEach-Object { $_.Format($false).ToLowerInvariant() -split ',\s*' -replace '^.*=', '' }
    if (@($Name | Where-Object { $known -notcontains $_.ToLowerInvariant() }).Count) { $certificate = $null }
}
if (-not $certificate) {
    Write-Step "Creating a certificate for: $($wanted -join ', ')"
    $names = $wanted | ForEach-Object { $ip = $null; if ([Net.IPAddress]::TryParse($_, [ref]$ip)) { "IPAddress=$_" } else { "DNS=$_" } }
    $certificate = New-SelfSignedCertificate -Subject "CN=$subject" -FriendlyName 'AlMamoun Server' -CertStoreLocation Cert:\LocalMachine\My -KeyAlgorithm RSA -KeyLength 2048 `
        -HashAlgorithm SHA256 -KeyExportPolicy NonExportable -KeyUsage DigitalSignature, KeyEncipherment -NotAfter (Get-Date).AddYears(10) `
        -TextExtension @("2.5.29.17={text}$($names -join '&')", '2.5.29.37={text}1.3.6.1.5.5.7.3.1', '2.5.29.19={text}ca=false')
}
$keyName = [Security.Cryptography.X509Certificates.RSACertificateExtensions]::GetRSAPrivateKey($certificate).Key.UniqueName
Invoke-Native icacls.exe @((Join-Path $env:ProgramData "Microsoft\Crypto\Keys\$keyName"), '/grant', "${account}:R", '/Q')
$publicFile = Join-Path $target 'AlMamoun.cer'
Export-Certificate -Cert $certificate -FilePath $publicFile -Force | Out-Null

# ── 4. SQL Server ─────────────────────────────────────────────────────────
Write-Step "Granting the service access to SQL Server ($SqlServer)"
$connection = New-Object Data.SqlClient.SqlConnection "Server=$SqlServer;Database=master;Integrated Security=true"
$connection.Open()
try {
    $command = $connection.CreateCommand()
    $command.CommandText = "IF SUSER_ID(N'$account') IS NULL CREATE LOGIN [$account] FROM WINDOWS; IF IS_SRVROLEMEMBER('dbcreator', N'$account') = 0 EXEC sp_addsrvrolemember N'$account', 'dbcreator';"
    [void]$command.ExecuteNonQuery()
    foreach ($item in $Database) {
        $quoted = '[' + $item.Replace(']', ']]') + ']'
        # القاعدة التي لم تُنشأ بعد تملكها الخدمة حين تستعيدها
        $command.CommandText = "IF EXISTS (SELECT 1 FROM sys.databases WHERE name = @name AND owner_sid <> SUSER_SID(N'$account')) ALTER AUTHORIZATION ON DATABASE::$quoted TO [$account];"
        $command.Parameters.Clear(); [void]$command.Parameters.AddWithValue('@name', $item)
        [void]$command.ExecuteNonQuery()
    }
} finally { $connection.Dispose() }

# ── 5. جدار الحماية والتشغيل ──────────────────────────────────────────────
Get-NetFirewallRule -Name 'AlMamoun-Https' -ErrorAction SilentlyContinue | Remove-NetFirewallRule
$profiles = if ($AllowPublicNetwork) { 'Any' } else { 'Domain', 'Private' }
New-NetFirewallRule -Name 'AlMamoun-Https' -DisplayName 'AlMamoun Server (HTTPS)' -Direction Inbound -Action Allow -Protocol TCP -LocalPort $HttpsPort -Program $exe `
    -RemoteAddress LocalSubnet -Profile $profiles | Out-Null

Write-Step 'Starting the service'
Start-Service $service
$session = $null
for ($i = 0; $i -lt 60 -and -not $session; $i++) {
    try { $session = Invoke-RestMethod "http://localhost:$LocalPort/api/auth" -TimeoutSec 10 } catch { $problem = $_; Start-Sleep -Milliseconds 500 }
}
if (-not $session) { throw "The service does not answer: $problem. See the Application event log, source AlMamoun.Presentation." }

Write-Host ''
Write-Host "AlMamoun is running. On this computer: http://localhost:$LocalPort   On the network: https://$($env:COMPUTERNAME.ToLowerInvariant()):$HttpsPort"
$sha256 = [Security.Cryptography.SHA256]::Create()
$fingerprint = [BitConverter]::ToString($sha256.ComputeHash($certificate.RawData)) -replace '-'
Write-Host "Certificate fingerprint (SHA-256), for the AlMamoun program on other devices: $fingerprint"
Write-Host "To open the server in a browser on another device, install $publicFile there once, as an administrator: certutil -addstore Root AlMamoun.cer"
if ($session.needsFirstAdmin) { Write-Host "No administrator has a password yet. Create the first one on this computer: http://localhost:$LocalPort/swagger (POST api/auth/first-admin)" }
if (-not $AllowPublicNetwork -and (Get-NetConnectionProfile | Where-Object { $_.NetworkCategory -eq 'Public' })) {
    Write-Warning 'Windows treats a connected network as public, so other devices on it cannot reach the server. Set the network to Private in Windows settings, or run this script again with -AllowPublicNetwork.'
}
