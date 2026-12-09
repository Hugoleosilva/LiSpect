$ErrorActionPreference = 'Stop'
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
& $csc /nologo /target:winexe /codepage:65001 /win32icon:"$here\src\LiSpect.ico" /out:"$here\LiSpect.exe" `
    /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll `
    "$here\src\Models.cs" "$here\src\Dialogs.cs" "$here\src\DarkControls.cs" "$here\src\MainForm.cs"
if ($LASTEXITCODE -eq 0) { Write-Host 'OK: LiSpect.exe gerado' }
