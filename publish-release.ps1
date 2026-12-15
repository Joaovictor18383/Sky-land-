$ErrorActionPreference = 'Stop'
$env:GCM_INTERACTIVE = 'Never'
$credential = "protocol=https`nhost=github.com`n`n" | git -C $PSScriptRoot credential fill
if ($LASTEXITCODE -ne 0) { throw 'A autenticação Git existente não está disponível.' }
$passwordLine = $credential | Where-Object { $_.StartsWith('password=') } | Select-Object -First 1
if (!$passwordLine) { throw 'Credencial Git indisponível.' }
$headers = @{Authorization=('Bearer ' + $passwordLine.Substring(9)); 'User-Agent'='SKY-LAND-Release'; Accept='application/vnd.github+json'}
$base = 'https://api.github.com/repos/Joaovictor18383/Sky-land-'
$head = (git -C $PSScriptRoot rev-parse HEAD).Trim()
$body = @{
    tag_name='v1.0.9'; target_commitish=$head; name='SKY LAND v1.0.9'; draft=$true; prerelease=$false
    body="Corrigido o fluxo de confirmação das dependências para evitar que a janela desapareça durante a animação. O pacote agora pede confirmação uma vez antes de verificar e instalar os componentes ausentes."
} | ConvertTo-Json
$release = Invoke-RestMethod -Uri ($base + '/releases') -Method Post -Headers $headers -Body $body -ContentType 'application/json'
$asset = Join-Path $PSScriptRoot 'release-v1.0.9\SKY LAND.exe'
$upload = $release.upload_url -replace '\{.*$', ''
$uploaded = Invoke-RestMethod -Uri ($upload + '?name=SKY.LAND.exe') -Method Post -Headers $headers -InFile $asset -ContentType 'application/octet-stream'
$published = Invoke-RestMethod -Uri ($base + '/releases/' + $release.id) -Method Patch -Headers $headers -Body '{"draft":false,"make_latest":"true"}' -ContentType 'application/json'
Write-Output ('Release publicada: ' + $published.html_url)
Write-Output ('Arquivo: ' + $uploaded.name + ', ' + $uploaded.size + ' bytes')
