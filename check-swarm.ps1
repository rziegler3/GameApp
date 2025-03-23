for ($i=1; $i -le 20; $i++) {
    Invoke-WebRequest -Uri http://localhost:7182/api/Instance/GetInstance -UseBasicParsing
    Start-Sleep -Milliseconds 2
}
