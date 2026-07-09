Add-Type -AssemblyName System.Drawing

# Load source image
$srcPath = 'C:\Users\chimichanga\.gemini\antigravity-ide\brain\7a204551-7969-4657-81e5-4907f9354876\crane_zoomed_1783579400249.png'
$bmp = [System.Drawing.Bitmap]::FromFile($srcPath)

# Resize to standard 256x256 for maximum compatibility and tiny file size
$newWidth = 256
$newHeight = 256
$resized = New-Object System.Drawing.Bitmap($newWidth, $newHeight)
$g = [System.Drawing.Graphics]::FromImage($resized)
$g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$g.DrawImage($bmp, 0, 0, $newWidth, $newHeight)
$g.Dispose()
$bmp.Dispose()

# Save resized image as PNG bytes
$ms = New-Object System.IO.MemoryStream
$resized.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
$bytes = $ms.ToArray()
$ms.Close()
$resized.Dispose()

# Write standard ICO file format
$fs = [System.IO.File]::Create('d:\Papery\icon.ico')

# Icon Header (6 bytes)
# Reserved (2 bytes) = 0
$fs.WriteByte(0); $fs.WriteByte(0)
# Type (2 bytes) = 1 (Icon)
$fs.WriteByte(1); $fs.WriteByte(0)
# Count (2 bytes) = 1 (One image)
$fs.WriteByte(1); $fs.WriteByte(0)

# Directory Entry (16 bytes)
# Width (1 byte) = 0 (means 256)
$fs.WriteByte(0)
# Height (1 byte) = 0 (means 256)
$fs.WriteByte(0)
# Color Count (1 byte) = 0 (no palette)
$fs.WriteByte(0)
# Reserved (1 byte) = 0
$fs.WriteByte(0)
# Color Planes (2 bytes) = 1 (Must be 1!)
$fs.WriteByte(1); $fs.WriteByte(0)
# Bits per pixel (2 bytes) = 32
$fs.WriteByte(32); $fs.WriteByte(0)
# Image Size (4 bytes)
$sizeBytes = [System.BitConverter]::GetBytes([uint32]$bytes.Length)
$fs.Write($sizeBytes, 0, 4)
# Image Offset (4 bytes) = 22 (6 bytes header + 16 bytes directory)
$offsetBytes = [System.BitConverter]::GetBytes([uint32]22)
$fs.Write($offsetBytes, 0, 4)

# Write PNG bytes
$fs.Write($bytes, 0, $bytes.Length)
$fs.Close()
