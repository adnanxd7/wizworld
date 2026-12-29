param([string]$Out='C:\Users\addu3\Desktop\wizworld\_tools\out\auto1',[int]$Max=420,[string]$More='')
# plays the finished app by itself, watches it, and closes it if it takes too long
if(Get-Process WizWorld -EA 0){'WizWorld is already open: not started';exit}
if(Test-Path $Out){Remove-Item "$Out\*.png","$Out\*.txt" -EA 0}
$p=Start-Process 'C:\Users\addu3\Desktop\wizworld\Build\WizWorld\WizWorld.exe' -ArgumentList (@('-logFile',"$Out.log",'-autoplay',$Out)+@($More -split ' ' | ? {$_})) -PassThru
$t=Get-Date; while(!$p.HasExited -and ((Get-Date)-$t).TotalSeconds -lt $Max){Start-Sleep 2}
if(!$p.HasExited){'too long, closing';[void]$p.CloseMainWindow(); if(!$p.WaitForExit(6000)){$p.Kill()}} else {"closed by itself, code $($p.ExitCode)"}
