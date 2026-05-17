$file = "c:\Users\Abdurahman\Documents\College\C#\ITAssetTicketingManager - Copy\Forms\SettingsUserControl.Designer.cs"
$content = [System.IO.File]::ReadAllText($file)

$insertAfter = "        btnAdd.MouseLeave += btnAdd_MouseLeave;"
$insertBlock = @"
        // 
        // btnManageKB
        // 
        btnManageKB.BackColor = Color.FromArgb(34, 197, 120);
        btnManageKB.Cursor = Cursors.Hand;
        btnManageKB.FlatAppearance.BorderSize = 0;
        btnManageKB.FlatStyle = FlatStyle.Flat;
        btnManageKB.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnManageKB.ForeColor = Color.White;
        btnManageKB.Margin = new Padding(6, 0, 0, 0);
        btnManageKB.Name = "btnManageKB";
        btnManageKB.Size = new Size(155, 36);
        btnManageKB.TabIndex = 2;
        btnManageKB.Text = "Add KB Article";
        btnManageKB.UseVisualStyleBackColor = false;
        btnManageKB.Click += btnManageKB_Click;
        btnManageKB.MouseEnter += btnManageKB_MouseEnter;
        btnManageKB.MouseLeave += btnManageKB_MouseLeave;
"@

$content = $content.Replace($insertAfter, $insertAfter + "`r`n" + $insertBlock)
[System.IO.File]::WriteAllText($file, $content)
Write-Host "Done."
