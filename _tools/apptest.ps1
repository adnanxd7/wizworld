param([string]$Times="12 40 62 84",[string]$Name='app',[string]$More='',[switch]$Keys)
Add-Type -AssemblyName System.Drawing
Add-Type @"
using System;using System.Runtime.InteropServices;
public class W{[DllImport("user32.dll")]public static extern bool GetWindowRect(IntPtr h,out R r);[DllImport("user32.dll")]public static extern bool SetProcessDPIAware();[DllImport("user32.dll")]public static extern IntPtr GetForegroundWindow();[DllImport("user32.dll")]public static extern void keybd_event(byte v,byte s,uint f,UIntPtr e);[DllImport("user32.dll")]public static extern uint MapVirtualKey(uint a,uint b);public static void Key(byte v,bool up){keybd_event(v,(byte)MapVirtualKey(v,0),up?2u:0u,UIntPtr.Zero);}public struct R{public int L,T,Ri,B;}}
"@
[void][W]::SetProcessDPIAware()
$o='C:\Users\addu3\Desktop\wizworld\_tools\out'
"free GB before: " + [math]::Round((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory/1MB,1)
$p=Start-Process 'C:\Users\addu3\Desktop\wizworld\Build\WizWorld\WizWorld.exe' -ArgumentList (@('-logFile',"$o\player.log")+@($More -split ' ' | ? {$_})) -PassThru
$At=$Times -split " " | % {[int]$_}; $t=Get-Date; $i=0
foreach($s in $At){ while(((Get-Date)-$t).TotalSeconds -lt $s){Start-Sleep -Milliseconds 300}; $p.Refresh(); if($Keys -and [W]::GetForegroundWindow() -eq $p.MainWindowHandle){ if($i -eq 1 -and !$k1){$k1=1;[W]::Key(9,$false);Start-Sleep -Milliseconds 1800;[W]::Key(9,$true)} if($i -eq 4 -and !$k2){$k2=1;[W]::Key(0x57,$false);Start-Sleep -Milliseconds 2500;[W]::Key(0x57,$true)} }; if($p.HasExited){"EXITED code $($p.ExitCode) before $s s";break}
 $r=New-Object W+R; [void][W]::GetWindowRect($p.MainWindowHandle,[ref]$r); $front=[W]::GetForegroundWindow() -eq $p.MainWindowHandle; "$s s window $($r.L),$($r.T) $($r.Ri-$r.L)x$($r.B-$r.T) front $front mem $([math]::Round($p.WorkingSet64/1MB)) MB responding $($p.Responding)"
 if($front){$b=New-Object Drawing.Bitmap ($r.Ri-$r.L),($r.B-$r.T);$g=[Drawing.Graphics]::FromImage($b);$g.CopyFromScreen($r.L,$r.T,0,0,$b.Size);$b.Save("$o\$Name$i.png");$g.Dispose();$b.Dispose()}; $i++ }
& nvidia-smi --query-gpu=utilization.gpu,memory.used --format=csv,noheader
if(!$p.HasExited){[void]$p.CloseMainWindow(); if(!$p.WaitForExit(6000)){$p.Kill()}}
