# Runs the golden set against POST api/Assistant/ask and writes a Markdown report.
# Usage (from the solution folder):  powershell -ExecutionPolicy Bypass -File .\scripts\run-golden-set.ps1 -Label v1
param(
    [string]$BaseUrl = "https://localhost:44318",
    [string]$Label = "v1"
)

$ErrorActionPreference = "Stop"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

function Send-Json($Url, $Object, $Headers) {
    # Send UTF-8 bytes, otherwise Windows PowerShell 5.1 breaks Arabic text
    $bytes = [System.Text.Encoding]::UTF8.GetBytes(($Object | ConvertTo-Json -Compress))
    Invoke-RestMethod -Method Post -Uri $Url -Body $bytes -Headers $Headers -ContentType "application/json; charset=utf-8" -TimeoutSec 600
}

# Credentials are typed at run time and never stored in this file
$email = Read-Host "Email of your test user"
$securePassword = Read-Host "Password" -AsSecureString
$password = (New-Object System.Net.NetworkCredential("", $securePassword)).Password

$login = Send-Json "$BaseUrl/api/Authentications/login" @{ email = $email; password = $password } @{}
$headers = @{ Authorization = "Bearer $($login.value)" }

function New-Case($Id, $Question, $Answerable, $Sections) {
    [pscustomobject]@{ Id = $Id; Question = $Question; Answerable = $Answerable; Sections = $Sections }
}

$cases = @(
    (New-Case 1  "كام غرامة التأخير في السداد؟" $false @())
    (New-Case 2  "What is the capital of France?" $false @())
    (New-Case 3  "What is a subscription?" $true @("Subscriptions", "الاشتراكات"))
    (New-Case 4  "ما هو المشترك؟" $true @("المشتركون", "Subscribers"))
    (New-Case 5  "How does the subscriber receive the invoice?" $true @("How an invoice reaches the subscriber", "كيف تصل الفاتورة إلى المشترك"))
    (New-Case 6  "How is consumption calculated on an invoice?" $true @("Invoices", "الفواتير"))
    (New-Case 7  "How is the invoice total calculated?" $false @())
    (New-Case 8  "Can I delete a subscriber who has subscriptions?" $true @("Subscribers", "المشتركون", "What billing staff can do in the system", "ماذا يستطيع موظفو الفوترة فعله في النظام"))
    (New-Case 9  "What happens if a property type has no pricing slabs?" $true @("Property types without pricing slabs", "أنواع العقارات التي ليس لها شرائح تسعير"))
    (New-Case 10 "How many pricing slabs are there?" $false @())
    (New-Case 11 "ما هي شريحة التسعير؟" $true @("ما هي شريحة التسعير", "What a pricing slab is"))
)

Write-Host "Warm-up question (not counted)..."
$null = Send-Json "$BaseUrl/api/Assistant/ask" @{ question = "What is a property type?" } $headers

$results = foreach ($case in $cases) {
    Write-Host "Question $($case.Id) of $($cases.Count)..."
    $timer = [System.Diagnostics.Stopwatch]::StartNew()
    $response = Send-Json "$BaseUrl/api/Assistant/ask" @{ question = $case.Question } $headers
    $timer.Stop()

    $answer = $response.value
    $sourceSections = @($answer.sources | ForEach-Object { $_.section })

    $sourceOk = "n/a"
    if ($case.Answerable) {
        $sourceOk = "no"
        foreach ($section in $sourceSections) {
            if ($case.Sections -contains $section) { $sourceOk = "yes" }
        }
    }

    [pscustomobject]@{
        Id         = $case.Id
        Question   = $case.Question
        Answerable = $case.Answerable
        Found      = [bool]$answer.found
        FoundOk    = ([bool]$answer.found -eq $case.Answerable)
        SourceOk   = $sourceOk
        Seconds    = [math]::Round($timer.Elapsed.TotalSeconds, 1)
        Sources    = (@($answer.sources | ForEach-Object { "$($_.document) / $($_.section)" }) -join "; ")
        Answer     = ($answer.answer -replace "\r?\n", " " -replace "\|", "/")
    }
}

$answerableRows = @($results | Where-Object { $_.Answerable })
$unanswerableRows = @($results | Where-Object { -not $_.Answerable })
$sourceCorrect = @($answerableRows | Where-Object { $_.SourceOk -eq "yes" }).Count
$refused = @($unanswerableRows | Where-Object { -not $_.Found }).Count
$average = [math]::Round(($results | Measure-Object -Property Seconds -Average).Average, 1)

$lines = @(
    "# Golden set run: $Label"
    ""
    "Date: $(Get-Date -Format 'yyyy-MM-dd HH:mm'). One run per question, after one warm-up question."
    ""
    "- Answerable questions with a correct source: $sourceCorrect of $($answerableRows.Count)"
    "- Unanswerable questions refused: $refused of $($unanswerableRows.Count)"
    "- Average time per question: $average s"
    "- Answer correctness is judged by hand in the last column."
    ""
    "| # | Question | Found | Found as expected | Right source | Seconds | Sources | Answer | Answer correct? |"
    "|---|---|---|---|---|---|---|---|---|"
)

foreach ($r in $results) {
    $lines += "| $($r.Id) | $($r.Question) | $($r.Found) | $($r.FoundOk) | $($r.SourceOk) | $($r.Seconds) | $($r.Sources) | $($r.Answer) | |"
}

$folder = Join-Path (Split-Path $PSScriptRoot -Parent) "docs"
if (-not (Test-Path $folder)) { New-Item -ItemType Directory -Path $folder | Out-Null }
$report = Join-Path $folder "golden-run-$Label.md"
$lines | Out-File -FilePath $report -Encoding utf8

$results | Format-Table Id, Found, FoundOk, SourceOk, Seconds -AutoSize
Write-Host "Correct source: $sourceCorrect/$($answerableRows.Count)  Refused: $refused/$($unanswerableRows.Count)  Average: $average s"
Write-Host "Report written to $report"
