param(
    [string]$RemoteHost = "localhost",
    [int]$Port = 8081,
    [string]$Password = "",
    [string]$Command = "listplayers",
    [int]$TimeoutSeconds = 5
)

Write-Host ("Telnet test: {0}:{1} command='{2}' timeout={3}s" -f $RemoteHost, $Port, $Command, $TimeoutSeconds)

try {
    $client = New-Object System.Net.Sockets.TcpClient
    $async = $client.BeginConnect($RemoteHost, $Port, $null, $null)
    $wait = $async.AsyncWaitHandle.WaitOne([TimeSpan]::FromSeconds($TimeoutSeconds))
    if (-not $wait -or -not $client.Connected) {
        Write-Host ("ERROR: Could not connect to {0}:{1}" -f $RemoteHost, $Port) -ForegroundColor Red
        exit 2
    }
    $client.EndConnect($async)

    $stream = $client.GetStream()
    $writer = New-Object System.IO.StreamWriter($stream)
    $reader = New-Object System.IO.StreamReader($stream)
    $writer.NewLine = "`r`n"
    $writer.AutoFlush = $true

    Start-Sleep -Milliseconds 200

    # Read any initial banner
    $sb = New-Object System.Text.StringBuilder
    $sw = [System.Diagnostics.Stopwatch]::StartNew()
    while ($sw.Elapsed.TotalSeconds -lt 1) {
        if ($stream.DataAvailable) {
            $buffer = New-Object Char[] 1024
            $read = $reader.Read($buffer, 0, $buffer.Length)
            if ($read -gt 0) { $sb.Append($buffer,0,$read) | Out-Null }
        }
        Start-Sleep -Milliseconds 50
    }
    $banner = $sb.ToString()
    if ($banner) { Write-Host ("Banner: `n{0}`n" -f $banner) }

    if ($Password) {
        Write-Host "Sending password..."
        $writer.WriteLine($Password)
        Start-Sleep -Milliseconds 200
        # read response after password
        $resp = ""
        $sw.Restart()
        while ($sw.Elapsed.TotalSeconds -lt 1) {
            if ($stream.DataAvailable) {
                $buffer = New-Object Char[] 1024
                $read = $reader.Read($buffer, 0, $buffer.Length)
                if ($read -gt 0) { $resp += -join $buffer[0..($read-1)] }
            }
            Start-Sleep -Milliseconds 50
        }
        if ($resp) { Write-Host ("After password response:`n{0}`n" -f $resp) }
    }

    Write-Host ("Sending command: {0}" -f $Command)
    $writer.WriteLine($Command)

    # Read response for TimeoutSeconds
    $out = ""
    $sw.Restart()
    $lastData = [System.Diagnostics.Stopwatch]::StartNew()
    while ($sw.Elapsed.TotalSeconds -lt $TimeoutSeconds) {
        while ($stream.DataAvailable) {
            $buffer = New-Object Char[] 2048
            $read = $reader.Read($buffer, 0, $buffer.Length)
            if ($read -gt 0) {
                $out += -join $buffer[0..($read-1)]
                $lastData.Restart()
            }
        }
        if ($lastData.ElapsedMilliseconds -gt 300 -and $out.Length -gt 0) { break }
        Start-Sleep -Milliseconds 100
    }

    if (-not $out) {
        Write-Host "No response received within timeout." -ForegroundColor Yellow
    }
    else {
        Write-Host "--- Response Start ---`n$out`n--- Response End ---" -ForegroundColor Green
    }

    $writer.Dispose()
    $reader.Dispose()
    $stream.Dispose()
    $client.Close()
}
catch {
    Write-Host ("ERROR: {0}" -f $_) -ForegroundColor Red
    exit 1
}
