$guid = "{8d4025db-3f0a-4b6d-ae83-77d9527deae2}"
$regPath = "HKLM:\SOFTWARE\SolidWorks\AddIns\$guid"

New-Item -Path $regPath -Force | Out-Null
New-ItemProperty -Path $regPath -Name "(Default)" -Value "Claude Review" -PropertyType String -Force | Out-Null
New-ItemProperty -Path $regPath -Name "Description" -Value "AI design review via Claude" -PropertyType String -Force | Out-Null
New-ItemProperty -Path $regPath -Name "LoadAtStartup" -Value 1 -PropertyType DWord -Force | Out-Null

Write-Host "SOLIDWORKS add-in registry entry created for $guid. Restart SOLIDWORKS."
